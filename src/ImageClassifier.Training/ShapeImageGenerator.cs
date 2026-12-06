using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

namespace ImageClassifier.Training;

/// <summary>
/// Etiketli eğitim veri setini kodla üretir: her kategori için rastgele renk, boyut,
/// konum, dönme açısı ve gürültü içeren 64x64 PNG şekil görüntüleri.
/// Aynı seed her zaman aynı veri setini üretir (tekrarlanabilirlik).
/// </summary>
public class ShapeImageGenerator
{
    public const int ImageSize = 64;

    /// <summary>Kategori adları = klasör adları = model etiketleri.</summary>
    public static readonly string[] Categories = ["Daire", "Kare", "Üçgen", "Yıldız"];

    private readonly Random _random;

    public ShapeImageGenerator(int seed) => _random = new Random(seed);

    /// <summary>Her kategori için <paramref name="perCategory"/> adet görüntü üretir.</summary>
    public void Generate(string outputFolder, int perCategory)
    {
        foreach (var category in Categories)
        {
            string dir = Path.Combine(outputFolder, category);
            Directory.CreateDirectory(dir);
            for (int i = 0; i < perCategory; i++)
            {
                using var bmp = Draw(category);
                bmp.Save(Path.Combine(dir, $"{category.ToLowerInvariant()}_{i:D3}.png"), ImageFormat.Png);
            }
        }
    }

    /// <summary>Tek bir şekil görüntüsü çizer.</summary>
    public Bitmap Draw(string category)
    {
        var bmp = new Bitmap(ImageSize, ImageSize);
        using var g = Graphics.FromImage(bmp);
        g.SmoothingMode = SmoothingMode.AntiAlias;

        // Arka plan açık renk (kâğıt gibi), şekil daha koyu renkli
        Color background = RandomColor(185, 256);
        Color fill = RandomColor(0, 150);
        g.Clear(background);
        AddNoise(bmp, background);

        float size = _random.Next(30, 54);                 // şeklin dış boyutu
        float cx = ImageSize / 2f + _random.Next(-5, 6);    // merkez kayması
        float cy = ImageSize / 2f + _random.Next(-5, 6);
        float angle = _random.Next(-20, 21);                // derece

        g.TranslateTransform(cx, cy);
        g.RotateTransform(angle);

        using var brush = new SolidBrush(fill);
        float r = size / 2f;
        switch (category)
        {
            case "Daire":
                g.FillEllipse(brush, -r, -r, size, size);
                break;
            case "Kare":
                float s = size * 0.85f;
                g.FillRectangle(brush, -s / 2, -s / 2, s, s);
                break;
            case "Üçgen":
                g.FillPolygon(brush, RegularPolygon(3, r));
                break;
            case "Yıldız":
                g.FillPolygon(brush, Star(5, r, r * 0.45f));
                break;
            default:
                throw new ArgumentException($"Bilinmeyen kategori: {category}");
        }
        return bmp;
    }

    private Color RandomColor(int min, int max) =>
        Color.FromArgb(_random.Next(min, max), _random.Next(min, max), _random.Next(min, max));

    /// <summary>Arka plana hafif piksel gürültüsü ekler (modelin ezber yapmasını zorlaştırır).</summary>
    private void AddNoise(Bitmap bmp, Color background)
    {
        for (int k = 0; k < 120; k++)
        {
            int x = _random.Next(ImageSize), y = _random.Next(ImageSize);
            int d = _random.Next(-40, 41);
            bmp.SetPixel(x, y, Color.FromArgb(
                Math.Clamp(background.R + d, 0, 255),
                Math.Clamp(background.G + d, 0, 255),
                Math.Clamp(background.B + d, 0, 255)));
        }
    }

    private static PointF[] RegularPolygon(int sides, float radius) =>
        Enumerable.Range(0, sides)
            .Select(i => Polar(radius, -90 + i * 360.0 / sides))
            .ToArray();

    private static PointF[] Star(int points, float outer, float inner) =>
        Enumerable.Range(0, points * 2)
            .Select(i => Polar(i % 2 == 0 ? outer : inner, -90 + i * 180.0 / points))
            .ToArray();

    private static PointF Polar(float radius, double degrees)
    {
        double rad = degrees * Math.PI / 180;
        return new PointF((float)(radius * Math.Cos(rad)), (float)(radius * Math.Sin(rad)));
    }
}
