namespace ImageClassifier.Core;

/// <summary>Model dosyası bulunamadığında veya yüklenemediğinde fırlatılır.</summary>
public class ModelLoadException(string message, Exception? inner = null)
    : Exception(message, inner);

/// <summary>Seçilen dosya yoksa, desteklenmiyorsa veya geçerli bir görüntü değilse fırlatılır.</summary>
public class InvalidImageException(string message, Exception? inner = null)
    : Exception(message, inner);
