namespace ImageClassifier.Core;

/// <summary>Bir sınıf ve o sınıfa ait olasılık.</summary>
public record ClassScore(string Label, float Probability);

/// <summary>
/// Arayüzün kullandığı, yorumlanmış tahmin sonucu.
/// </summary>
public record PredictionResult(
    string ImagePath,
    string PredictedLabel,
    float Confidence,
    IReadOnlyList<ClassScore> Scores,
    string? Error = null)
{
    /// <summary>Tahmin başarılı oldu mu (dosya hatası yoksa true).</summary>
    public bool IsSuccess => Error is null;

    public string FileName => Path.GetFileName(ImagePath);

    /// <summary>Dosya okunamadığında toplu tahminde kullanılan hatalı sonuç.</summary>
    public static PredictionResult Failed(string imagePath, string error) =>
        new(imagePath, "-", 0f, [], error);
}
