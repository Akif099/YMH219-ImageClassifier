namespace ImageClassifier.Core;

/// <summary>
/// Eğitim ve tahminde ortak kullanılan sabitler. İkisinin aynı olması gerekir.
/// </summary>
public static class ImageSettings
{
    /// <summary>Görüntüler modele verilmeden önce bu boyuta küçültülür.</summary>
    public const int Width = 32;
    public const int Height = 32;

    /// <summary>Uygulamanın kabul ettiği dosya uzantıları.</summary>
    public static readonly string[] SupportedExtensions = [".png", ".jpg", ".jpeg", ".bmp", ".gif"];

    public static bool IsSupported(string path) =>
        SupportedExtensions.Contains(Path.GetExtension(path).ToLowerInvariant());

    /// <summary>OpenFileDialog filtresi.</summary>
    public static string DialogFilter =>
        "Görüntü dosyaları|" + string.Join(";", SupportedExtensions.Select(e => "*" + e)) + "|Tüm dosyalar|*.*";
}
