using System.Globalization;
using System.Text;

namespace ImageClassifier.Core;

/// <summary>
/// Tahmin sonuçlarını CSV dosyasına yazar (Excel'de açılabilir, ayırıcı: ';').
/// </summary>
public static class CsvResultWriter
{
    private const char Separator = ';';

    public static void Write(string filePath, IEnumerable<PredictionResult> results, IReadOnlyList<string> labels)
    {
        var sb = new StringBuilder();
        var header = new List<string> { "Dosya", "Tahmin", "Guven" };
        header.AddRange(labels.Select(l => "P(" + l + ")"));
        header.Add("Hata");
        sb.AppendLine(string.Join(Separator, header.Select(Escape)));

        foreach (var r in results)
        {
            var row = new List<string>
            {
                r.FileName,
                r.PredictedLabel,
                r.IsSuccess ? FormatPercent(r.Confidence) : ""
            };
            foreach (var label in labels)
            {
                var score = r.Scores.FirstOrDefault(s => s.Label == label);
                row.Add(score is null ? "" : FormatPercent(score.Probability));
            }
            row.Add(r.Error ?? "");
            sb.AppendLine(string.Join(Separator, row.Select(Escape)));
        }

        // UTF-8 BOM: Excel Türkçe karakterleri doğru göstersin
        File.WriteAllText(filePath, sb.ToString(), new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));
    }

    private static string FormatPercent(float p) => (p * 100).ToString("0.00", CultureInfo.InvariantCulture);

    private static string Escape(string value)
    {
        value = value.Replace("\r", " ").Replace("\n", " ");
        return value.Contains(Separator) || value.Contains('"')
            ? "\"" + value.Replace("\"", "\"\"") + "\""
            : value;
    }
}
