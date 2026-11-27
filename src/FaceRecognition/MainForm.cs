using OpenCvSharp;

namespace Homework;

public sealed class MainForm : StudioForm
{
    private FaceService? service;
    private VideoCapture? camera;
    private Mat? current;
    private readonly System.Windows.Forms.Timer timer = new() { Interval = 120 };
    private readonly PictureBox picture = new() { Dock = DockStyle.Fill, SizeMode = PictureBoxSizeMode.Zoom, BackColor = Ui.Surface };
    private readonly RichTextBox results = Ui.Editor(true);
    private readonly TextBox label = Ui.Input("", 160);
    private readonly NumericUpDown cameraIndex = new() { Minimum = 0, Maximum = 10, Width = 50, Margin = new Padding(4, 9, 4, 4) };
    private readonly NumericUpDown threshold = new() { Minimum = 10, Maximum = 200, Value = 70, Width = 60, Margin = new Padding(4, 9, 4, 4) };
    private readonly CheckBox consent = new() { Text = "Örnek bana ait / gönüllü izinli", AutoSize = true, Margin = new Padding(4, 12, 4, 4) };
    private bool busy;
    public MainForm() : base("Face Lab", "OpenCV ile yüz algılama ve yerel LBPH tanıma · İki sentetik demo etiketiyle hazır.", "05")
    {
        label.PlaceholderText = "Yeni örnek etiketi";
        var grid = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1 };
        grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 68)); grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 32));
        grid.Controls.Add(picture, 0, 0);
        var side = new Panel { Dock = DockStyle.Fill, Padding = new Padding(16, 0, 0, 0) };
        side.Controls.Add(results); side.Controls.Add(new Label { Text = "ALGILAMA / TAHMİN", Dock = DockStyle.Top, Height = 38, ForeColor = Ui.Accent }); grid.Controls.Add(side, 1, 0);
        Body.Controls.Add(grid);
        Body.Controls.Add(Ui.Bar(label, consent, Ui.Button("Örnek ekle", (_, _) => AddSample()), Ui.Button("Modeli eğit", (_, _) => Train()), Ui.Label("Eşik", 35), threshold));
        Body.Controls.Add(Ui.Bar(Ui.Label("Kamera", 60), cameraIndex, Ui.Button("Kamera başlat", (_, _) => StartCamera(), true), Ui.Button("Durdur", (_, _) => StopCamera()), Ui.Button("Görüntü seç", (_, _) => SelectImage()), Ui.Button("Demo A", (_, _) => LoadDemo("Sentetik-A")), Ui.Button("Demo B", (_, _) => LoadDemo("Sentetik-B"))));
        timer.Tick += (_, _) => ReadFrame();
        Shown += (_, _) => Guard(() => { service = new FaceService(); Train(); LoadDemo("Sentetik-A"); });
        threshold.ValueChanged += (_, _) => Guard(() => { if (service != null) service.Threshold = (double)threshold.Value; if (current != null) ProcessImage(); });
    }
    private FaceService Service => service ?? throw new InvalidOperationException("Yüz modeli kullanılamıyor; Assets klasörünü kontrol et.");
    private void Train() => Guard(() => Report(Service.Train(FaceService.DemoFolder, FaceService.LocalFolder)));
    private void LoadDemo(string name) => Guard(() =>
    {
        StopCamera();
        string file = Path.Combine(FaceService.DemoFolder, name, "portrait.png");
        LoadImage(file); Report(name + " · Yapay üretilmiş yerel örnek; gerçek kişi kimliği değildir.");
    });
    private void SelectImage()
    {
        using var dialog = new OpenFileDialog { Filter = "Görüntüler|*.png;*.jpg;*.jpeg;*.bmp" };
        if (dialog.ShowDialog(this) == DialogResult.OK) Guard(() => { StopCamera(); LoadImage(dialog.FileName); });
    }
    private void LoadImage(string file)
    {
        using var image = Cv2.ImRead(file);
        if (image.Empty()) throw new InvalidDataException("Görüntü dosyası okunamadı.");
        SetImage(image); ProcessImage();
    }
    private void SetImage(Mat image)
    {
        current?.Dispose(); current = new Mat();
        double scale = Math.Min(1, 1000.0 / Math.Max(image.Width, image.Height));
        Cv2.Resize(image, current, new OpenCvSharp.Size(), scale, scale);
    }
    private void ProcessImage()
    {
        if (current == null) return;
        using var annotated = current.Clone();
        var faces = Service.Analyze(current);
        foreach (var face in faces)
        {
            Cv2.Rectangle(annotated, face.Bounds, new Scalar(181, 220, 65), 3);
            Cv2.PutText(annotated, face.Label, new OpenCvSharp.Point(face.Bounds.X, Math.Max(25, face.Bounds.Y - 12)), HersheyFonts.HersheySimplex, .7, new Scalar(181, 220, 65), 2);
        }
        var previous = picture.Image; picture.Image = FaceService.ToBitmap(annotated); previous?.Dispose();
        results.Text = $"{faces.Length} yüz algılandı\n\nMODEL\n{Service.ClassCount} etiket / {Service.SampleCount} örnek\n\n";
        foreach (var face in faces) results.AppendText($"{face.Label}\nLBPH uzaklığı: {(double.IsFinite(face.Distance) && face.Distance < 1e10 ? face.Distance.ToString("F2") : "eşik dışı / yok")}\n\n");
        results.AppendText($"Eşik: {threshold.Value}\nDüşük uzaklık daha yakın eşleşmedir; yüzde güven değildir.\n\nSentetik demolar eğitim örneğinin geri tanınmasını gösterir. Gerçek başarı ölçümü değildir.");
        Report(faces.Length == 0 ? "Yüz bulunamadı. Önden ve iyi aydınlatılmış bir görüntü dene." : $"{faces.Length} yüz işlendi · Tüm işlem yerel.");
    }
    private void StartCamera() => Guard(() =>
    {
        _ = Service; StopCamera();
        var next = new VideoCapture((int)cameraIndex.Value, VideoCaptureAPIs.DSHOW);
        if (!next.IsOpened()) { next.Dispose(); throw new InvalidOperationException("Kamera açılamadı. Bağlantıyı, kamera numarasını ve uygulama izinlerini kontrol et."); }
        camera = next; timer.Start(); Report("Kamera açık · Durdur ile kapatabilirsin.");
    });
    private void ReadFrame()
    {
        if (busy || camera == null) return;
        busy = true;
        try
        {
            using var frame = new Mat();
            if (!camera.Read(frame) || frame.Empty()) throw new IOException("Kameradan görüntü alınamadı.");
            SetImage(frame); ProcessImage();
        }
        catch (Exception ex) { StopCamera(); Report("Kamera hatası: " + ex.Message); }
        finally { busy = false; }
    }
    private void StopCamera() { timer.Stop(); camera?.Dispose(); camera = null; Report("Kamera kapalı."); }
    private void AddSample() => Guard(() =>
    {
        if (!consent.Checked) throw new InvalidOperationException("Yalnızca kendine ait veya gönüllü izinli örnekleri ekle ve kutuyu işaretle.");
        if (current == null) throw new InvalidOperationException("Önce bir görüntü aç veya kamerayı başlat.");
        Service.AddSample(current, label.Text); Train(); ProcessImage(); Report("Örnek yerel klasöre eklendi ve model yeniden eğitildi.");
    });
    public override Task PrepareCapture(int step) { LoadDemo(step == 1 ? "Sentetik-A" : "Sentetik-B"); return Task.CompletedTask; }
    protected override void Dispose(bool disposing)
    {
        if (disposing) { timer.Dispose(); camera?.Dispose(); current?.Dispose(); picture.Image?.Dispose(); service?.Dispose(); }
        base.Dispose(disposing);
    }
}
