using OpenCvSharp;
using OpenCvSharp.Face;

namespace Homework;

public sealed record FaceResult(Rect Bounds, string Label, double Distance);

public sealed class FaceService : IDisposable
{
    private readonly CascadeClassifier detector;
    private LBPHFaceRecognizer? recognizer;
    private readonly Dictionary<int, string> labels = [];
    public int SampleCount { get; private set; }
    public int ClassCount => labels.Count;
    public double Threshold { get; set; } = 70;
    public static string DemoFolder => Path.Combine(AppContext.BaseDirectory, "Assets", "Samples");
    public static string LocalFolder => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "YMH219", "FaceRecognition", "samples");
    public FaceService(string? cascadePath = null)
    {
        string path = cascadePath ?? Path.Combine(AppContext.BaseDirectory, "Assets", "haarcascade_frontalface_default.xml");
        if (!File.Exists(path)) throw new FileNotFoundException("Yüz algılama modeli bulunamadı. Assets klasörünü kontrol et.", path);
        detector = new CascadeClassifier(path);
        if (detector.Empty()) { detector.Dispose(); throw new InvalidDataException("Yüz algılama modeli yüklenemedi."); }
    }
    public Rect[] Detect(Mat image)
    {
        using var gray = new Mat();
        if (image.Channels() == 1) image.CopyTo(gray); else Cv2.CvtColor(image, gray, ColorConversionCodes.BGR2GRAY);
        Cv2.EqualizeHist(gray, gray);
        return detector.DetectMultiScale(gray, 1.1, 5, HaarDetectionTypes.ScaleImage, new OpenCvSharp.Size(60, 60));
    }
    private static Mat Normalize(Mat image, Rect rectangle)
    {
        using var crop = new Mat(image, rectangle);
        using var gray = new Mat();
        if (crop.Channels() == 1) crop.CopyTo(gray); else Cv2.CvtColor(crop, gray, ColorConversionCodes.BGR2GRAY);
        var normalized = new Mat();
        Cv2.Resize(gray, normalized, new OpenCvSharp.Size(160, 160));
        Cv2.EqualizeHist(normalized, normalized);
        return normalized;
    }
    public string Train(params string[] roots)
    {
        var images = new List<Mat>(); var ids = new List<int>(); var nextLabels = new Dictionary<int, string>();
        int skipped = 0;
        try
        {
            foreach (var root in roots.Where(Directory.Exists))
            {
                foreach (string directory in Directory.GetDirectories(root).Order())
                {
                    string label = Path.GetFileName(directory);
                    int id = nextLabels.FirstOrDefault(x => x.Value == label, new KeyValuePair<int, string>(-1, "")).Key;
                    if (id < 0) id = nextLabels.Count;
                    foreach (string file in Directory.GetFiles(directory).Where(x => new[] { ".png", ".jpg", ".jpeg", ".bmp" }.Contains(Path.GetExtension(x).ToLowerInvariant())))
                    {
                        using var image = Cv2.ImRead(file);
                        if (image.Empty()) { skipped++; continue; }
                        var faces = Detect(image);
                        if (faces.Length != 1) { skipped++; continue; }
                        images.Add(Normalize(image, faces[0])); ids.Add(id); nextLabels[id] = label;
                    }
                }
            }
            if (images.Count == 0) throw new InvalidOperationException("Eğitim için tek yüz içeren etiketli örnekler ekle.");
            var next = LBPHFaceRecognizer.Create(1, 8, 8, 8, Threshold);
            try { next.Train(images, ids); } catch { next.Dispose(); throw; }
            recognizer?.Dispose(); recognizer = next;
            labels.Clear(); foreach (var pair in nextLabels) labels[pair.Key] = pair.Value;
            SampleCount = images.Count;
            return $"Model hazır · {ClassCount} etiket · {SampleCount} örnek · {skipped} atlanan dosya";
        }
        finally { foreach (var image in images) image.Dispose(); }
    }
    public FaceResult[] Analyze(Mat image)
    {
        var results = new List<FaceResult>();
        foreach (var rectangle in Detect(image))
        {
            string label = "Eğitim gerekli"; double distance = double.NaN;
            if (recognizer != null)
            {
                using var normalized = Normalize(image, rectangle);
                recognizer.SetThreshold(Threshold);
                recognizer.Predict(normalized, out int id, out distance);
                label = id >= 0 && labels.TryGetValue(id, out string? name) ? name : "Bilinmeyen";
            }
            results.Add(new FaceResult(rectangle, label, distance));
        }
        return results.ToArray();
    }
    public void AddSample(Mat image, string label)
    {
        label = label.Trim();
        if (label.Length is < 1 or > 40 || label.Any(x => !(char.IsLetterOrDigit(x) || x is '-' or '_' or ' '))) throw new ArgumentException("Etiket 1–40 karakter olmalı; harf, sayı, boşluk, - ve _ kullan.");
        if (Detect(image).Length != 1) throw new InvalidOperationException("Örnekte tam olarak bir yüz görünmeli.");
        string directory = Path.Combine(LocalFolder, label);
        Directory.CreateDirectory(directory);
        string path = Path.Combine(directory, Guid.NewGuid() + ".png");
        if (!Cv2.ImWrite(path, image)) throw new IOException("Örnek kaydedilemedi.");
    }
    public static Bitmap ToBitmap(Mat image)
    {
        Cv2.ImEncode(".bmp", image, out byte[] bytes);
        using var stream = new MemoryStream(bytes);
        using var bitmap = new Bitmap(stream);
        return new Bitmap(bitmap);
    }
    public void Dispose() { recognizer?.Dispose(); detector.Dispose(); }
}
