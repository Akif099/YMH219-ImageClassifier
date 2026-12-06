namespace ImageClassifier.App;

partial class MainForm
{
    /// <summary>Required designer variable.</summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary>Clean up any resources being used.</summary>
    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            components?.Dispose();
            _classifier?.Dispose();
            pictureBoxImage.Image?.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    private void InitializeComponent()
    {
        toolStrip = new ToolStrip();
        btnSelectImage = new ToolStripButton();
        btnBatch = new ToolStripButton();
        toolStripSeparator1 = new ToolStripSeparator();
        btnSaveCsv = new ToolStripButton();
        btnClear = new ToolStripButton();
        toolStripSeparator2 = new ToolStripSeparator();
        btnLoadModel = new ToolStripButton();
        statusStrip = new StatusStrip();
        lblStatus = new ToolStripStatusLabel();
        progressBar = new ToolStripProgressBar();
        lblModel = new ToolStripStatusLabel();
        splitContainer = new SplitContainer();
        tableTop = new TableLayoutPanel();
        groupImage = new GroupBox();
        pictureBoxImage = new PictureBox();
        lblDropHint = new Label();
        groupResult = new GroupBox();
        listViewScores = new ListView();
        colLabel = new ColumnHeader();
        colProbability = new ColumnHeader();
        lblScoresTitle = new Label();
        lblConfidence = new Label();
        lblPrediction = new Label();
        lblPredictionTitle = new Label();
        groupHistory = new GroupBox();
        gridResults = new DataGridView();
        colFile = new DataGridViewTextBoxColumn();
        colPredicted = new DataGridViewTextBoxColumn();
        colConfidence = new DataGridViewTextBoxColumn();
        colError = new DataGridViewTextBoxColumn();
        toolStrip.SuspendLayout();
        statusStrip.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)splitContainer).BeginInit();
        splitContainer.Panel1.SuspendLayout();
        splitContainer.Panel2.SuspendLayout();
        splitContainer.SuspendLayout();
        tableTop.SuspendLayout();
        groupImage.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)pictureBoxImage).BeginInit();
        groupResult.SuspendLayout();
        groupHistory.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)gridResults).BeginInit();
        SuspendLayout();
        //
        // toolStrip
        //
        toolStrip.GripStyle = ToolStripGripStyle.Hidden;
        toolStrip.ImageScalingSize = new Size(20, 20);
        toolStrip.Items.AddRange(new ToolStripItem[] { btnSelectImage, btnBatch, toolStripSeparator1, btnSaveCsv, btnClear, toolStripSeparator2, btnLoadModel });
        toolStrip.Location = new Point(0, 0);
        toolStrip.Name = "toolStrip";
        toolStrip.Padding = new Padding(6, 4, 6, 4);
        toolStrip.Size = new Size(1000, 35);
        toolStrip.TabIndex = 0;
        //
        // btnSelectImage
        //
        btnSelectImage.DisplayStyle = ToolStripItemDisplayStyle.Text;
        btnSelectImage.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
        btnSelectImage.Name = "btnSelectImage";
        btnSelectImage.Size = new Size(120, 24);
        btnSelectImage.Text = "📂 Görüntü Seç…";
        btnSelectImage.ToolTipText = "Bir görüntü seç ve kategorisini tahmin et (Ctrl+O)";
        btnSelectImage.Click += btnSelectImage_Click;
        //
        // btnBatch
        //
        btnBatch.DisplayStyle = ToolStripItemDisplayStyle.Text;
        btnBatch.Name = "btnBatch";
        btnBatch.Size = new Size(150, 24);
        btnBatch.Text = "🗂 Klasörü Toplu Tahmin Et…";
        btnBatch.ToolTipText = "Bir klasördeki tüm görüntüleri tahmin et";
        btnBatch.Click += btnBatch_Click;
        //
        // toolStripSeparator1
        //
        toolStripSeparator1.Name = "toolStripSeparator1";
        toolStripSeparator1.Size = new Size(6, 27);
        //
        // btnSaveCsv
        //
        btnSaveCsv.DisplayStyle = ToolStripItemDisplayStyle.Text;
        btnSaveCsv.Enabled = false;
        btnSaveCsv.Name = "btnSaveCsv";
        btnSaveCsv.Size = new Size(140, 24);
        btnSaveCsv.Text = "💾 Sonuçları Kaydet (CSV)…";
        btnSaveCsv.ToolTipText = "Tahmin geçmişini CSV dosyasına kaydet (Ctrl+S)";
        btnSaveCsv.Click += btnSaveCsv_Click;
        //
        // btnClear
        //
        btnClear.DisplayStyle = ToolStripItemDisplayStyle.Text;
        btnClear.Enabled = false;
        btnClear.Name = "btnClear";
        btnClear.Size = new Size(70, 24);
        btnClear.Text = "🧹 Temizle";
        btnClear.Click += btnClear_Click;
        //
        // toolStripSeparator2
        //
        toolStripSeparator2.Name = "toolStripSeparator2";
        toolStripSeparator2.Size = new Size(6, 27);
        //
        // btnLoadModel
        //
        btnLoadModel.Alignment = ToolStripItemAlignment.Right;
        btnLoadModel.DisplayStyle = ToolStripItemDisplayStyle.Text;
        btnLoadModel.Name = "btnLoadModel";
        btnLoadModel.Size = new Size(100, 24);
        btnLoadModel.Text = "🧠 Model Seç…";
        btnLoadModel.ToolTipText = "Farklı bir ML.NET model dosyası (.zip) yükle";
        btnLoadModel.Click += btnLoadModel_Click;
        //
        // statusStrip
        //
        statusStrip.ImageScalingSize = new Size(20, 20);
        statusStrip.Items.AddRange(new ToolStripItem[] { lblStatus, progressBar, lblModel });
        statusStrip.Location = new Point(0, 676);
        statusStrip.Name = "statusStrip";
        statusStrip.Size = new Size(1000, 24);
        statusStrip.TabIndex = 2;
        //
        // lblStatus
        //
        lblStatus.Name = "lblStatus";
        lblStatus.Size = new Size(600, 18);
        lblStatus.Spring = true;
        lblStatus.Text = "Hazır";
        lblStatus.TextAlign = ContentAlignment.MiddleLeft;
        //
        // progressBar
        //
        progressBar.Name = "progressBar";
        progressBar.Size = new Size(150, 16);
        progressBar.Visible = false;
        //
        // lblModel
        //
        lblModel.Name = "lblModel";
        lblModel.Size = new Size(120, 18);
        lblModel.Text = "Model: -";
        //
        // splitContainer
        //
        splitContainer.Dock = DockStyle.Fill;
        splitContainer.Location = new Point(0, 35);
        splitContainer.Name = "splitContainer";
        splitContainer.Orientation = Orientation.Horizontal;
        //
        // splitContainer.Panel1
        //
        splitContainer.Panel1.Controls.Add(tableTop);
        splitContainer.Panel1.Padding = new Padding(8, 8, 8, 0);
        //
        // splitContainer.Panel2
        //
        splitContainer.Panel2.Controls.Add(groupHistory);
        splitContainer.Panel2.Padding = new Padding(8, 0, 8, 8);
        splitContainer.Size = new Size(1000, 641);
        splitContainer.SplitterDistance = 410;
        splitContainer.TabIndex = 1;
        //
        // tableTop
        //
        tableTop.ColumnCount = 2;
        tableTop.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        tableTop.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        tableTop.Controls.Add(groupImage, 0, 0);
        tableTop.Controls.Add(groupResult, 1, 0);
        tableTop.Dock = DockStyle.Fill;
        tableTop.Location = new Point(8, 8);
        tableTop.Name = "tableTop";
        tableTop.RowCount = 1;
        tableTop.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tableTop.Size = new Size(984, 402);
        tableTop.TabIndex = 0;
        //
        // groupImage
        //
        groupImage.Controls.Add(pictureBoxImage);
        groupImage.Controls.Add(lblDropHint);
        groupImage.Dock = DockStyle.Fill;
        groupImage.Name = "groupImage";
        groupImage.Padding = new Padding(8);
        groupImage.TabIndex = 0;
        groupImage.TabStop = false;
        groupImage.Text = "Seçilen görüntü";
        //
        // pictureBoxImage
        //
        pictureBoxImage.BackColor = Color.WhiteSmoke;
        pictureBoxImage.BorderStyle = BorderStyle.FixedSingle;
        pictureBoxImage.Dock = DockStyle.Fill;
        pictureBoxImage.Name = "pictureBoxImage";
        pictureBoxImage.SizeMode = PictureBoxSizeMode.Zoom;
        pictureBoxImage.TabIndex = 0;
        pictureBoxImage.TabStop = false;
        pictureBoxImage.Cursor = Cursors.Hand;
        pictureBoxImage.Click += btnSelectImage_Click;
        //
        // lblDropHint
        //
        lblDropHint.Dock = DockStyle.Bottom;
        lblDropHint.ForeColor = SystemColors.GrayText;
        lblDropHint.Name = "lblDropHint";
        lblDropHint.Size = new Size(476, 24);
        lblDropHint.Text = "Görüntüyü buraya tıklayarak seçebilir veya sürükleyip bırakabilirsiniz.";
        lblDropHint.TextAlign = ContentAlignment.MiddleCenter;
        //
        // groupResult
        //
        groupResult.Controls.Add(listViewScores);
        groupResult.Controls.Add(lblScoresTitle);
        groupResult.Controls.Add(lblConfidence);
        groupResult.Controls.Add(lblPrediction);
        groupResult.Controls.Add(lblPredictionTitle);
        groupResult.Dock = DockStyle.Fill;
        groupResult.Name = "groupResult";
        groupResult.Padding = new Padding(10);
        groupResult.TabIndex = 1;
        groupResult.TabStop = false;
        groupResult.Text = "Tahmin sonucu";
        //
        // listViewScores
        //
        listViewScores.Columns.AddRange(new ColumnHeader[] { colLabel, colProbability });
        listViewScores.Dock = DockStyle.Fill;
        listViewScores.FullRowSelect = true;
        listViewScores.HeaderStyle = ColumnHeaderStyle.Nonclickable;
        listViewScores.Name = "listViewScores";
        listViewScores.TabIndex = 4;
        listViewScores.UseCompatibleStateImageBehavior = false;
        listViewScores.View = View.Details;
        listViewScores.OwnerDraw = true;
        listViewScores.DrawColumnHeader += listViewScores_DrawColumnHeader;
        listViewScores.DrawSubItem += listViewScores_DrawSubItem;
        listViewScores.Resize += listViewScores_Resize;
        //
        // colLabel
        //
        colLabel.Text = "Kategori";
        colLabel.Width = 160;
        //
        // colProbability
        //
        colProbability.Text = "Olasılık";
        colProbability.Width = 260;
        //
        // lblScoresTitle
        //
        lblScoresTitle.Dock = DockStyle.Top;
        lblScoresTitle.Name = "lblScoresTitle";
        lblScoresTitle.Size = new Size(460, 28);
        lblScoresTitle.Text = "Tüm sınıfların güven skorları:";
        lblScoresTitle.TextAlign = ContentAlignment.BottomLeft;
        //
        // lblConfidence
        //
        lblConfidence.Dock = DockStyle.Top;
        lblConfidence.Font = new Font("Segoe UI", 12F);
        lblConfidence.Name = "lblConfidence";
        lblConfidence.Size = new Size(460, 30);
        lblConfidence.Text = "Güven: -";
        //
        // lblPrediction
        //
        lblPrediction.Dock = DockStyle.Top;
        lblPrediction.Font = new Font("Segoe UI", 26F, FontStyle.Bold);
        lblPrediction.ForeColor = Color.FromArgb(31, 78, 121);
        lblPrediction.Name = "lblPrediction";
        lblPrediction.Size = new Size(460, 56);
        lblPrediction.Text = "-";
        //
        // lblPredictionTitle
        //
        lblPredictionTitle.Dock = DockStyle.Top;
        lblPredictionTitle.Name = "lblPredictionTitle";
        lblPredictionTitle.Size = new Size(460, 22);
        lblPredictionTitle.Text = "Tahmin edilen kategori:";
        //
        // groupHistory
        //
        groupHistory.Controls.Add(gridResults);
        groupHistory.Dock = DockStyle.Fill;
        groupHistory.Name = "groupHistory";
        groupHistory.Padding = new Padding(8);
        groupHistory.TabIndex = 0;
        groupHistory.TabStop = false;
        groupHistory.Text = "Tahmin geçmişi / toplu tahmin sonuçları (satıra tıklayınca görüntü açılır)";
        //
        // gridResults
        //
        gridResults.AllowUserToAddRows = false;
        gridResults.AllowUserToDeleteRows = false;
        gridResults.AllowUserToResizeRows = false;
        gridResults.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        gridResults.BackgroundColor = SystemColors.Window;
        gridResults.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        gridResults.Columns.AddRange(new DataGridViewColumn[] { colFile, colPredicted, colConfidence, colError });
        gridResults.Dock = DockStyle.Fill;
        gridResults.MultiSelect = false;
        gridResults.Name = "gridResults";
        gridResults.ReadOnly = true;
        gridResults.RowHeadersVisible = false;
        gridResults.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        gridResults.TabIndex = 0;
        gridResults.SelectionChanged += gridResults_SelectionChanged;
        //
        // colFile
        //
        colFile.FillWeight = 35F;
        colFile.HeaderText = "Dosya";
        colFile.Name = "colFile";
        colFile.ReadOnly = true;
        //
        // colPredicted
        //
        colPredicted.FillWeight = 20F;
        colPredicted.HeaderText = "Tahmin";
        colPredicted.Name = "colPredicted";
        colPredicted.ReadOnly = true;
        //
        // colConfidence
        //
        colConfidence.FillWeight = 15F;
        colConfidence.HeaderText = "Güven";
        colConfidence.Name = "colConfidence";
        colConfidence.ReadOnly = true;
        //
        // colError
        //
        colError.FillWeight = 30F;
        colError.HeaderText = "Hata";
        colError.Name = "colError";
        colError.ReadOnly = true;
        //
        // MainForm
        //
        AllowDrop = true;
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1000, 700);
        Controls.Add(splitContainer);
        Controls.Add(statusStrip);
        Controls.Add(toolStrip);
        Font = new Font("Segoe UI", 9F);
        KeyPreview = true;
        MinimumSize = new Size(760, 560);
        Name = "MainForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "ML.NET Görüntü Sınıflandırıcı — Şekil Tanıma";
        Load += MainForm_Load;
        Shown += MainForm_Shown;
        DragDrop += MainForm_DragDrop;
        DragEnter += MainForm_DragEnter;
        KeyDown += MainForm_KeyDown;
        toolStrip.ResumeLayout(false);
        toolStrip.PerformLayout();
        statusStrip.ResumeLayout(false);
        statusStrip.PerformLayout();
        splitContainer.Panel1.ResumeLayout(false);
        splitContainer.Panel2.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)splitContainer).EndInit();
        splitContainer.ResumeLayout(false);
        tableTop.ResumeLayout(false);
        groupImage.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)pictureBoxImage).EndInit();
        groupResult.ResumeLayout(false);
        groupHistory.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)gridResults).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private ToolStrip toolStrip;
    private ToolStripButton btnSelectImage;
    private ToolStripButton btnBatch;
    private ToolStripSeparator toolStripSeparator1;
    private ToolStripButton btnSaveCsv;
    private ToolStripButton btnClear;
    private ToolStripSeparator toolStripSeparator2;
    private ToolStripButton btnLoadModel;
    private StatusStrip statusStrip;
    private ToolStripStatusLabel lblStatus;
    private ToolStripProgressBar progressBar;
    private ToolStripStatusLabel lblModel;
    private SplitContainer splitContainer;
    private TableLayoutPanel tableTop;
    private GroupBox groupImage;
    private PictureBox pictureBoxImage;
    private Label lblDropHint;
    private GroupBox groupResult;
    private ListView listViewScores;
    private ColumnHeader colLabel;
    private ColumnHeader colProbability;
    private Label lblScoresTitle;
    private Label lblConfidence;
    private Label lblPrediction;
    private Label lblPredictionTitle;
    private GroupBox groupHistory;
    private DataGridView gridResults;
    private DataGridViewTextBoxColumn colFile;
    private DataGridViewTextBoxColumn colPredicted;
    private DataGridViewTextBoxColumn colConfidence;
    private DataGridViewTextBoxColumn colError;
}
