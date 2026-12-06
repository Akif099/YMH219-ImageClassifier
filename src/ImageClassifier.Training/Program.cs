using System.Globalization;
using ImageClassifier.Core;
using ImageClassifier.Training;

// Kullanım:
//   dotnet run --project src/ImageClassifier.Training            -> veri yoksa üret, eğit, modeli kaydet
//   dotnet run --project src/ImageClassifier.Training -- --regenerate   -> veri setini silip yeniden üret
//   dotnet run --project src/ImageClassifier.Training -- --data D:\benim_veri   -> kendi klasörünle eğit
//
// Klasör yapısı: <veri>/<KategoriAdi>/*.png

const int ImagesPerCategory = 500;
const int DatasetSeed = 42;
const int SampleSeed = 2026; // örnek görüntüler eğitim verisinden farklı olsun

Console.OutputEncoding = System.Text.Encoding.UTF8;
CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("tr-TR");

string root = FindRepositoryRoot();
string dataFolder = GetArg("--data") ?? Path.Combine(root, "data", "shapes");
string modelPath = GetArg("--out") ?? Path.Combine(root, "src", "ImageClassifier.App", "Model", "ShapeModel.zip");
string samplesFolder = Path.Combine(root, "samples");
bool customData = GetArg("--data") is not null;

try
{
    if (!customData && (args.Contains("--regenerate") || !Directory.Exists(dataFolder)))
    {
        if (Directory.Exists(dataFolder)) Directory.Delete(dataFolder, recursive: true);
        Console.WriteLine($"Veri seti üretiliyor: {ShapeImageGenerator.Categories.Length} kategori x {ImagesPerCategory} görüntü -> {dataFolder}");
        new ShapeImageGenerator(DatasetSeed).Generate(dataFolder, ImagesPerCategory);
    }

    if (!customData && !Directory.Exists(samplesFolder))
    {
        Console.WriteLine($"Deneme görüntüleri üretiliyor -> {samplesFolder}");
        GenerateSamples(samplesFolder);
    }

    Console.WriteLine("Model eğitiliyor (CPU)...");
    var report = new ModelTrainer(seed: 1).TrainAndSave(dataFolder, modelPath);

    Console.WriteLine();
    Console.WriteLine($"Kategoriler      : {string.Join(", ", report.Labels)}");
    Console.WriteLine($"Eğitim / Test    : {report.TrainCount} / {report.TestCount} görüntü");
    Console.WriteLine($"Micro doğruluk   : {report.MicroAccuracy:P2}");
    Console.WriteLine($"Macro doğruluk   : {report.MacroAccuracy:P2}");
    Console.WriteLine($"Log-loss         : {report.LogLoss:F4}");
    Console.WriteLine($"Süre             : {report.Duration.TotalSeconds:F1} sn");
    Console.WriteLine();
    Console.WriteLine(report.ConfusionMatrix);
    Console.WriteLine($"Model kaydedildi : {modelPath}");
    return 0;
}
catch (Exception ex)
{
    Console.Error.WriteLine("HATA: " + ex.Message);
    return 1;
}

string? GetArg(string name)
{
    int i = Array.IndexOf(args, name);
    return i >= 0 && i + 1 < args.Length ? args[i + 1] : null;
}

// .slnx dosyasını bulana kadar yukarı çık: proje nereden çalıştırılırsa çalıştırılsın yollar doğru olsun
static string FindRepositoryRoot()
{
    var dir = new DirectoryInfo(AppContext.BaseDirectory);
    while (dir is not null && !dir.EnumerateFiles("*.slnx").Any())
        dir = dir.Parent;
    return dir?.FullName ?? Directory.GetCurrentDirectory();
}

// Uygulamada denemek için eğitimde kullanılmayan birkaç görüntü + hata yönetimini göstermek için bozuk bir dosya
static void GenerateSamples(string folder)
{
    Directory.CreateDirectory(folder);
    var generator = new ShapeImageGenerator(SampleSeed);
    foreach (var category in ShapeImageGenerator.Categories)
    {
        for (int i = 1; i <= 3; i++)
        {
            using var bmp = generator.Draw(category);
            bmp.Save(Path.Combine(folder, $"ornek_{category.ToLowerInvariant()}_{i}.png"), System.Drawing.Imaging.ImageFormat.Png);
        }
    }
    File.WriteAllText(Path.Combine(folder, "bozuk_dosya.png"), "Bu bir görüntü değil; hata yönetimini denemek içindir.");
}
