namespace ImageClassifier.App;

static class Program
{
    /// <summary>
    /// Uygulamanın giriş noktası.
    /// İsteğe bağlı argüman: bir görüntü dosyası (açılışta tahmin edilir)
    /// veya bir klasör (açılışta toplu tahmin yapılır).
    /// </summary>
    [STAThread]
    static void Main(string[] args)
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new MainForm(args.FirstOrDefault()));
    }
}
