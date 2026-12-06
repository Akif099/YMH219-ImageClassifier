using Microsoft.ML.Data;

namespace ImageClassifier.Core;

/// <summary>
/// Modelin ham çıktısı: tahmin edilen etiket ve her sınıf için olasılık.
/// </summary>
public class ModelOutput
{
    [ColumnName("PredictedLabel")]
    public string PredictedLabel { get; set; } = string.Empty;

    /// <summary>Sınıf olasılıkları; sırası modelin etiket sırasıyla aynıdır.</summary>
    [ColumnName("Score")]
    public float[] Score { get; set; } = [];
}
