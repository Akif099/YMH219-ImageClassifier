namespace ImageClassifier.Core;

/// <summary>
/// Modele verilen tek bir satır: görüntünün dosya yolu ve (eğitimde) etiketi.
/// </summary>
public class ModelInput
{
    /// <summary>Görüntü dosyasının tam yolu.</summary>
    public string ImagePath { get; set; } = string.Empty;

    /// <summary>Kategori adı (eğitimde klasör adından gelir, tahminde boş bırakılır).</summary>
    public string Label { get; set; } = string.Empty;
}
