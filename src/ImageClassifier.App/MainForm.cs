using ImageClassifier.Core;

namespace ImageClassifier.App;

/// <summary>
/// Ana pencere: görüntü seçme, tahmin gösterme, toplu tahmin ve CSV'ye kaydetme.
/// Makine öğrenmesi işleri <see cref="ImageClassifierService"/> sınıfına devredilir.
/// </summary>
public partial class MainForm : Form
{
    private static readonly string DefaultModelPath =
        Path.Combine(AppContext.BaseDirectory, "Model", "ShapeModel.zip");

    private ImageClassifierService? _classifier;
    private readonly List<PredictionResult> _history = [];
    private readonly string? _startupPath;
    private bool _busy;

    public MainForm(string? startupPath = null)
    {
        _startupPath = startupPath;
        InitializeComponent();
    }

    // ------------------------------------------------------------------ Model

    private void MainForm_Load(object? sender, EventArgs e) => LoadModel(DefaultModelPath);

    /// <summary>Açılışta komut satırından bir dosya/klasör verildiyse onu işler.</summary>
    private async void MainForm_Shown(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(_startupPath) || _classifier is null) return;
        if (Directory.Exists(_startupPath)) await RunBatchAsync(_startupPath);
        else ClassifyImage(_startupPath);
    }

    private bool LoadModel(string modelPath)
    {
        try
        {
            var loaded = ImageClassifierService.Load(modelPath);
            _classifier?.Dispose();
            _classifier = loaded;
            lblModel.Text = $"Model: {Path.GetFileName(modelPath)} ({string.Join(", ", loaded.Labels)})";
            SetStatus($"Model yüklendi. {loaded.Labels.Count} kategori tanınıyor. Bir görüntü seçin.");
            return true;
        }
        catch (ModelLoadException ex)
        {
            ShowError("Model yüklenemedi", ex.Message);
            SetStatus("Model yüklenemedi — 'Model Seç…' ile geçerli bir model dosyası seçin.");
            if (_classifier is null) lblModel.Text = "Model: yok";
            return false;
        }
        finally
        {
            UpdateButtons();
        }
    }

    private void btnLoadModel_Click(object? sender, EventArgs e)
    {
        using var dialog = new OpenFileDialog
        {
            Title = "ML.NET model dosyası seç",
            Filter = "ML.NET modeli (*.zip)|*.zip|Tüm dosyalar|*.*",
            InitialDirectory = Path.GetDirectoryName(_classifier?.ModelPath ?? DefaultModelPath)
        };
        if (dialog.ShowDialog(this) == DialogResult.OK)
            LoadModel(dialog.FileName);
    }

    // ------------------------------------------------------------------ Tek görüntü

    private void btnSelectImage_Click(object? sender, EventArgs e)
    {
        if (_classifier is null || _busy) return;

        using var dialog = new OpenFileDialog
        {
            Title = "Sınıflandırılacak görüntüyü seç",
            Filter = ImageSettings.DialogFilter
        };
        if (dialog.ShowDialog(this) == DialogResult.OK)
            ClassifyImage(dialog.FileName);
    }

    /// <summary>Görüntüyü doğrular, PictureBox'ta gösterir, tahmin eder ve sonucu ekrana yazar.</summary>
    private void ClassifyImage(string path)
    {
        if (_classifier is null) return;
        try
        {
            Cursor = Cursors.WaitCursor;
            var result = _classifier.Predict(path); // geçersiz dosyada InvalidImageException
            ShowImage(path);
            ShowResult(result);
            AddToHistory([result]);
            SetStatus($"{result.FileName} → {result.PredictedLabel} (%{result.Confidence * 100:0.0})");
        }
        catch (InvalidImageException ex)
        {
            ClearResult();
            AddToHistory([PredictionResult.Failed(path, ex.Message)]);
            ShowWarning("Geçersiz dosya", ex.Message);
            SetStatus("Tahmin yapılamadı: " + Path.GetFileName(path));
        }
        catch (Exception ex)
        {
            ShowError("Beklenmeyen hata", ex.Message);
        }
        finally
        {
            Cursor = Cursors.Default;
        }
    }

    // ------------------------------------------------------------------ Toplu tahmin

    private async void btnBatch_Click(object? sender, EventArgs e)
    {
        if (_classifier is null || _busy) return;

        using var dialog = new FolderBrowserDialog
        {
            Description = "Tahmin edilecek görüntülerin bulunduğu klasörü seçin",
            UseDescriptionForTitle = true
        };
        if (dialog.ShowDialog(this) == DialogResult.OK)
            await RunBatchAsync(dialog.SelectedPath);
    }

    /// <summary>Klasördeki görüntüleri arka planda tahmin eder; arayüz donmaz, ilerleme çubuğu güncellenir.</summary>
    private async Task RunBatchAsync(string folder)
    {
        if (_classifier is null) return;
        var classifier = _classifier;

        PredictionResult? first = null;
        SetBusy(true);
        var progress = new Progress<(int Done, int Total)>(p =>
        {
            progressBar.Maximum = Math.Max(p.Total, 1);
            progressBar.Value = p.Done;
            SetStatus($"Toplu tahmin: {p.Done}/{p.Total}");
        });

        try
        {
            var results = await Task.Run(() => classifier.PredictFolder(folder, progress));
            if (results.Count == 0)
            {
                ShowWarning("Görüntü bulunamadı",
                    $"Seçilen klasörde desteklenen görüntü yok.\nDesteklenenler: {string.Join(", ", ImageSettings.SupportedExtensions)}");
                SetStatus("Klasörde görüntü bulunamadı.");
                return;
            }

            AddToHistory(results);
            int ok = results.Count(r => r.IsSuccess);
            var summary = results.Where(r => r.IsSuccess)
                .GroupBy(r => r.PredictedLabel)
                .OrderByDescending(g => g.Count())
                .Select(g => $"{g.Key}: {g.Count()}");
            SetStatus($"Toplu tahmin bitti: {ok}/{results.Count} görüntü tahmin edildi ({string.Join(", ", summary)})"
                      + (ok < results.Count ? $", {results.Count - ok} dosya okunamadı." : "."));

            first = results.FirstOrDefault(r => r.IsSuccess);
        }
        catch (Exception ex)
        {
            ShowError("Toplu tahmin başarısız", ex.Message);
            SetStatus("Toplu tahmin başarısız.");
        }
        finally
        {
            SetBusy(false);
        }

        // İlk başarılı sonucu üst panelde göster (meşgulken seçim olayları yok sayıldığı için en sonda)
        if (first is not null) SelectHistoryRow(first);
    }

    // ------------------------------------------------------------------ Geçmiş ve CSV

    private void AddToHistory(IEnumerable<PredictionResult> results)
    {
        foreach (var r in results)
        {
            _history.Add(r);
            int index = gridResults.Rows.Add(
                r.FileName,
                r.PredictedLabel,
                r.IsSuccess ? $"%{r.Confidence * 100:0.0}" : "",
                r.Error ?? "");
            var row = gridResults.Rows[index];
            row.Tag = r;
            if (!r.IsSuccess)
                row.DefaultCellStyle.ForeColor = Color.Firebrick;
        }
        UpdateButtons();
    }

    private void SelectHistoryRow(PredictionResult result)
    {
        foreach (DataGridViewRow row in gridResults.Rows)
        {
            if (ReferenceEquals(row.Tag, result))
            {
                gridResults.ClearSelection();
                row.Selected = true;
                gridResults_SelectionChanged(gridResults, EventArgs.Empty);
                gridResults.FirstDisplayedScrollingRowIndex = row.Index;
                return;
            }
        }
    }

    private void gridResults_SelectionChanged(object? sender, EventArgs e)
    {
        if (_busy || gridResults.SelectedRows.Count == 0) return;
        if (gridResults.SelectedRows[0].Tag is not PredictionResult r) return;

        if (r.IsSuccess)
        {
            ShowImage(r.ImagePath);
            ShowResult(r);
        }
        else
        {
            ClearResult();
            lblConfidence.Text = "Bu dosya okunamadı.";
        }
    }

    private void btnSaveCsv_Click(object? sender, EventArgs e)
    {
        if (_history.Count == 0 || _classifier is null) return;

        using var dialog = new SaveFileDialog
        {
            Title = "Tahmin sonuçlarını kaydet",
            Filter = "CSV dosyası (*.csv)|*.csv",
            FileName = $"tahminler_{DateTime.Now:yyyyMMdd_HHmmss}.csv"
        };
        if (dialog.ShowDialog(this) != DialogResult.OK) return;

        try
        {
            CsvResultWriter.Write(dialog.FileName, _history, _classifier.Labels);
            SetStatus($"{_history.Count} sonuç kaydedildi: {dialog.FileName}");
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            ShowError("Kaydedilemedi", $"Dosya yazılamadı (başka bir programda açık olabilir):\n{ex.Message}");
        }
    }

    private void btnClear_Click(object? sender, EventArgs e)
    {
        _history.Clear();
        gridResults.Rows.Clear();
        ClearResult();
        SetStatus("Geçmiş temizlendi.");
        UpdateButtons();
    }

    // ------------------------------------------------------------------ Sürükle-bırak ve kısayollar

    private void MainForm_DragEnter(object? sender, DragEventArgs e)
    {
        bool hasFile = e.Data?.GetDataPresent(DataFormats.FileDrop) == true && _classifier is not null && !_busy;
        e.Effect = hasFile ? DragDropEffects.Copy : DragDropEffects.None;
    }

    private async void MainForm_DragDrop(object? sender, DragEventArgs e)
    {
        if (e.Data?.GetData(DataFormats.FileDrop) is not string[] { Length: > 0 } paths) return;
        if (Directory.Exists(paths[0])) await RunBatchAsync(paths[0]);
        else ClassifyImage(paths[0]);
    }

    private void MainForm_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.Control && e.KeyCode == Keys.O) { btnSelectImage_Click(sender, e); e.Handled = true; }
        else if (e.Control && e.KeyCode == Keys.S) { btnSaveCsv_Click(sender, e); e.Handled = true; }
    }

    // ------------------------------------------------------------------ Arayüz yardımcıları

    /// <summary>
    /// Görüntüyü belleğe kopyalayarak gösterir; böylece dosya kilitli kalmaz.
    /// </summary>
    private void ShowImage(string path)
    {
        try
        {
            using var stream = File.OpenRead(path);
            using var original = Image.FromStream(stream);
            var copy = new Bitmap(original);
            var old = pictureBoxImage.Image;
            pictureBoxImage.Image = copy;
            old?.Dispose();
            groupImage.Text = $"Seçilen görüntü — {Path.GetFileName(path)} ({original.Width}x{original.Height})";
        }
        catch (Exception ex) when (ex is IOException or ArgumentException or OutOfMemoryException)
        {
            // Dosya tahmin sonrası silinmiş/değişmiş olabilir; tahmini engellemesin
            pictureBoxImage.Image = null;
            groupImage.Text = "Seçilen görüntü — gösterilemedi";
        }
    }

    private void ShowResult(PredictionResult result)
    {
        lblPrediction.Text = result.PredictedLabel;
        lblConfidence.Text = $"Güven: %{result.Confidence * 100:0.0}  —  {ConfidenceComment(result.Confidence)}";
        lblConfidence.ForeColor = ConfidenceColor(result.Confidence);

        listViewScores.BeginUpdate();
        listViewScores.Items.Clear();
        foreach (var score in result.Scores)
        {
            var item = new ListViewItem(score.Label) { Tag = score.Probability };
            item.SubItems.Add($"%{score.Probability * 100:0.0}");
            if (score.Label == result.PredictedLabel)
                item.Font = new Font(listViewScores.Font, FontStyle.Bold);
            listViewScores.Items.Add(item);
        }
        listViewScores.EndUpdate();
    }

    // Olasılık sütununa yatay çubuk çizilir (OwnerDraw)
    private void listViewScores_DrawColumnHeader(object? sender, DrawListViewColumnHeaderEventArgs e) =>
        e.DrawDefault = true;

    private void listViewScores_DrawSubItem(object? sender, DrawListViewSubItemEventArgs e)
    {
        if (e.ColumnIndex != 1 || e.Item?.Tag is not float p || e.SubItem is null)
        {
            e.DrawDefault = true;
            return;
        }

        var bounds = e.Bounds;
        e.Graphics.FillRectangle(SystemBrushes.Window, bounds);

        const int textWidth = 60;
        var barArea = new Rectangle(bounds.X + 4, bounds.Y + 4, Math.Max(bounds.Width - textWidth - 12, 10), bounds.Height - 8);
        using (var back = new SolidBrush(Color.Gainsboro))
            e.Graphics.FillRectangle(back, barArea);
        using (var fill = new SolidBrush(ConfidenceColor(p)))
            e.Graphics.FillRectangle(fill, barArea with { Width = (int)(barArea.Width * Math.Clamp(p, 0f, 1f)) });

        var textArea = new Rectangle(barArea.Right + 6, bounds.Y, textWidth, bounds.Height);
        TextRenderer.DrawText(e.Graphics, e.SubItem.Text, e.Item.Font, textArea, SystemColors.WindowText,
            TextFormatFlags.VerticalCenter | TextFormatFlags.Left);
    }

    private void listViewScores_Resize(object? sender, EventArgs e) =>
        colProbability.Width = Math.Max(listViewScores.ClientSize.Width - colLabel.Width - 4, 100);

    private void ClearResult()
    {
        lblPrediction.Text = "-";
        lblConfidence.Text = "Güven: -";
        lblConfidence.ForeColor = SystemColors.ControlText;
        listViewScores.Items.Clear();
        var old = pictureBoxImage.Image;
        pictureBoxImage.Image = null;
        old?.Dispose();
        groupImage.Text = "Seçilen görüntü";
    }

    private static string ConfidenceComment(float p) => p switch
    {
        >= 0.85f => "model emin",
        >= 0.60f => "model büyük ölçüde emin",
        _ => "model kararsız, sonuca temkinli yaklaşın"
    };

    private static Color ConfidenceColor(float p) => p switch
    {
        >= 0.85f => Color.SeaGreen,
        >= 0.60f => Color.DarkOrange,
        _ => Color.Firebrick
    };

    private void SetBusy(bool busy)
    {
        _busy = busy;
        progressBar.Visible = busy;
        progressBar.Value = 0;
        Cursor = busy ? Cursors.AppStarting : Cursors.Default;
        UpdateButtons();
    }

    private void UpdateButtons()
    {
        bool ready = _classifier is not null && !_busy;
        btnSelectImage.Enabled = ready;
        btnBatch.Enabled = ready;
        btnLoadModel.Enabled = !_busy;
        btnSaveCsv.Enabled = ready && _history.Count > 0;
        btnClear.Enabled = !_busy && _history.Count > 0;
    }

    private void SetStatus(string text) => lblStatus.Text = text;

    private void ShowError(string title, string message) =>
        MessageBox.Show(this, message, title, MessageBoxButtons.OK, MessageBoxIcon.Error);

    private void ShowWarning(string title, string message) =>
        MessageBox.Show(this, message, title, MessageBoxButtons.OK, MessageBoxIcon.Warning);
}
