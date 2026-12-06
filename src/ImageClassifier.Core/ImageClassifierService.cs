using Microsoft.ML;
using Microsoft.ML.Data;

namespace ImageClassifier.Core;

/// <summary>
/// Eğitilmiş ML.NET modelini yükler ve görüntüler için tahmin üretir.
/// Arayüz (WinForms) yalnızca bu sınıfla konuşur; ML.NET ayrıntıları burada kalır.
/// </summary>
public sealed class ImageClassifierService : IDisposable
{
    private readonly PredictionEngine<ModelInput, ModelOutput> _engine;
    private readonly object _engineLock = new(); // PredictionEngine thread-safe değildir

    /// <summary>Modelin tanıdığı kategoriler (Score dizisiyle aynı sırada).</summary>
    public IReadOnlyList<string> Labels { get; }

    public string ModelPath { get; }

    private ImageClassifierService(string modelPath, PredictionEngine<ModelInput, ModelOutput> engine, IReadOnlyList<string> labels)
    {
        ModelPath = modelPath;
        _engine = engine;
        Labels = labels;
    }

    /// <summary>
    /// Model dosyasını yükler. Dosya yoksa veya bozuksa <see cref="ModelLoadException"/> fırlatır.
    /// </summary>
    public static ImageClassifierService Load(string modelPath)
    {
        if (!File.Exists(modelPath))
            throw new ModelLoadException($"Model dosyası bulunamadı:\n{modelPath}\n\nÖnce ImageClassifier.Training projesini çalıştırarak modeli eğitin.");

        try
        {
            var mlContext = new MLContext();
            ITransformer model = mlContext.Model.Load(modelPath, out _);
            var engine = mlContext.Model.CreatePredictionEngine<ModelInput, ModelOutput>(model);
            return new ImageClassifierService(modelPath, engine, ReadLabels(engine.OutputSchema));
        }
        catch (Exception ex)
        {
            throw new ModelLoadException($"Model dosyası yüklenemedi (bozuk veya uyumsuz olabilir):\n{modelPath}", ex);
        }
    }

    /// <summary>Score sütununun slot adlarından kategori isimlerini okur.</summary>
    private static IReadOnlyList<string> ReadLabels(DataViewSchema schema)
    {
        VBuffer<ReadOnlyMemory<char>> slotNames = default;
        schema["Score"].Annotations.GetValue("SlotNames", ref slotNames);
        return slotNames.DenseValues().Select(n => n.ToString()).ToArray();
    }

    /// <summary>
    /// Tek bir görüntü için tahmin yapar. Dosya geçersizse <see cref="InvalidImageException"/> fırlatır.
    /// </summary>
    public PredictionResult Predict(string imagePath)
    {
        ValidateImage(imagePath);

        ModelOutput output;
        lock (_engineLock)
        {
            output = _engine.Predict(new ModelInput { ImagePath = Path.GetFullPath(imagePath) });
        }

        var scores = Labels
            .Zip(output.Score, (label, p) => new ClassScore(label, p))
            .OrderByDescending(s => s.Probability)
            .ToList();

        float confidence = scores.FirstOrDefault(s => s.Label == output.PredictedLabel)?.Probability ?? 0f;
        return new PredictionResult(imagePath, output.PredictedLabel, confidence, scores);
    }

    /// <summary>
    /// Klasördeki desteklenen tüm görüntüleri tahmin eder. Okunamayan dosyalar
    /// işlemi durdurmaz, sonuç listesine hata mesajıyla eklenir.
    /// </summary>
    public IReadOnlyList<PredictionResult> PredictFolder(
        string folderPath,
        IProgress<(int Done, int Total)>? progress = null,
        CancellationToken cancellationToken = default)
    {
        if (!Directory.Exists(folderPath))
            throw new DirectoryNotFoundException($"Klasör bulunamadı: {folderPath}");

        var files = Directory.EnumerateFiles(folderPath)
            .Where(ImageSettings.IsSupported)
            .OrderBy(f => f, StringComparer.CurrentCultureIgnoreCase)
            .ToList();

        var results = new List<PredictionResult>(files.Count);
        for (int i = 0; i < files.Count; i++)
        {
            cancellationToken.ThrowIfCancellationRequested();
            try
            {
                results.Add(Predict(files[i]));
            }
            catch (InvalidImageException ex)
            {
                results.Add(PredictionResult.Failed(files[i], ex.Message));
            }
            progress?.Report((i + 1, files.Count));
        }
        return results;
    }

    /// <summary>Dosyanın var olduğunu, uzantısının desteklendiğini ve gerçekten çözülebilir bir görüntü olduğunu kontrol eder.</summary>
    public static void ValidateImage(string imagePath)
    {
        if (string.IsNullOrWhiteSpace(imagePath) || !File.Exists(imagePath))
            throw new InvalidImageException($"Dosya bulunamadı: {imagePath}");

        if (!ImageSettings.IsSupported(imagePath))
            throw new InvalidImageException(
                $"Desteklenmeyen dosya türü: {Path.GetExtension(imagePath)}\nDesteklenenler: {string.Join(", ", ImageSettings.SupportedExtensions)}");

        try
        {
            using var image = MLImage.CreateFromFile(imagePath);
            if (image.Width == 0 || image.Height == 0)
                throw new InvalidImageException($"Görüntü boş: {Path.GetFileName(imagePath)}");
        }
        catch (InvalidImageException) { throw; }
        catch (Exception ex)
        {
            throw new InvalidImageException($"Dosya geçerli bir görüntü değil veya bozuk: {Path.GetFileName(imagePath)}", ex);
        }
    }

    public void Dispose() => _engine.Dispose();
}
