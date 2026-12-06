using Microsoft.ML;
using Microsoft.ML.Data;

namespace ImageClassifier.Core;

/// <summary>Eğitim sonunda test kümesi üzerinde hesaplanan ölçümler.</summary>
public record TrainingReport(
    int TrainCount,
    int TestCount,
    IReadOnlyList<string> Labels,
    double MicroAccuracy,
    double MacroAccuracy,
    double LogLoss,
    string ConfusionMatrix,
    TimeSpan Duration);

/// <summary>
/// Klasör yapısındaki etiketli görüntülerden ML.NET modeli eğitir.
/// Beklenen yapı: dataFolder/KategoriAdi/*.png  (alt klasör adı = etiket)
/// </summary>
public class ModelTrainer
{
    private readonly MLContext _mlContext;

    public ModelTrainer(int seed = 1)
    {
        _mlContext = new MLContext(seed);
    }

    /// <summary>Alt klasörleri etiket olarak okuyup veri listesi çıkarır.</summary>
    public static List<ModelInput> LoadDataset(string dataFolder)
    {
        if (!Directory.Exists(dataFolder))
            throw new DirectoryNotFoundException($"Veri klasörü bulunamadı: {dataFolder}");

        var items = Directory.EnumerateDirectories(dataFolder)
            .SelectMany(dir => Directory.EnumerateFiles(dir)
                .Where(ImageSettings.IsSupported)
                .Select(file => new ModelInput
                {
                    ImagePath = Path.GetFullPath(file),
                    Label = Path.GetFileName(dir)
                }))
            .ToList();

        int labelCount = items.Select(i => i.Label).Distinct().Count();
        if (labelCount < 2)
            throw new InvalidOperationException("En az iki kategori (alt klasör) gerekli.");

        return items;
    }

    /// <summary>
    /// Görüntü işleme + sınıflandırma hattı:
    /// etiket → anahtar, görüntüyü yükle, 32x32'ye küçült, gri tonlamaya çevir,
    /// pikselleri özellik vektörüne çevir, her görüntüyü kendi içinde kontrast-normalize et
    /// (renk/parlaklık farkı önemsizleşir, şeklin kendisi öne çıkar),
    /// çok sınıflı lojistik regresyon (L-BFGS) ile eğit.
    /// </summary>
    private IEstimator<ITransformer> BuildPipeline() =>
        _mlContext.Transforms.Conversion.MapValueToKey(outputColumnName: "LabelKey", inputColumnName: nameof(ModelInput.Label))
            .Append(_mlContext.Transforms.LoadImages(outputColumnName: "Image", imageFolder: "", inputColumnName: nameof(ModelInput.ImagePath)))
            .Append(_mlContext.Transforms.ResizeImages(outputColumnName: "ImageResized", ImageSettings.Width, ImageSettings.Height, inputColumnName: "Image"))
            .Append(_mlContext.Transforms.ConvertToGrayscale(outputColumnName: "ImageGray", inputColumnName: "ImageResized"))
            .Append(_mlContext.Transforms.ExtractPixels(outputColumnName: "Pixels", inputColumnName: "ImageGray",
                colorsToExtract: Microsoft.ML.Transforms.Image.ImagePixelExtractingEstimator.ColorBits.Red, scaleImage: 1f / 255f))
            .Append(_mlContext.Transforms.NormalizeGlobalContrast(outputColumnName: "Features", inputColumnName: "Pixels",
                ensureZeroMean: true, ensureUnitStandardDeviation: true))
            .Append(_mlContext.MulticlassClassification.Trainers.LbfgsMaximumEntropy(labelColumnName: "LabelKey", featureColumnName: "Features"))
            .Append(_mlContext.Transforms.Conversion.MapKeyToValue(outputColumnName: "PredictedLabel", inputColumnName: "PredictedLabel"));

    /// <summary>Veriyi %80 eğitim / %20 test olarak böler, eğitir, değerlendirir ve modeli kaydeder.</summary>
    public TrainingReport TrainAndSave(string dataFolder, string modelPath, double testFraction = 0.2)
    {
        var started = DateTime.Now;
        var items = LoadDataset(dataFolder);

        IDataView all = _mlContext.Data.LoadFromEnumerable(items);
        all = _mlContext.Data.ShuffleRows(all);
        var split = _mlContext.Data.TrainTestSplit(all, testFraction);

        ITransformer model = BuildPipeline().Fit(split.TrainSet);

        IDataView predictions = model.Transform(split.TestSet);
        var metrics = _mlContext.MulticlassClassification.Evaluate(predictions, labelColumnName: "LabelKey");

        Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(modelPath))!);
        _mlContext.Model.Save(model, all.Schema, modelPath);

        VBuffer<ReadOnlyMemory<char>> slotNames = default;
        predictions.Schema["Score"].Annotations.GetValue("SlotNames", ref slotNames);

        int testCount = (int)(_mlContext.Data.CreateEnumerable<ModelInput>(split.TestSet, reuseRowObject: false).Count());
        return new TrainingReport(
            TrainCount: items.Count - testCount,
            TestCount: testCount,
            Labels: slotNames.DenseValues().Select(n => n.ToString()).ToArray(),
            MicroAccuracy: metrics.MicroAccuracy,
            MacroAccuracy: metrics.MacroAccuracy,
            LogLoss: metrics.LogLoss,
            ConfusionMatrix: metrics.ConfusionMatrix.GetFormattedConfusionTable(),
            Duration: DateTime.Now - started);
    }
}
