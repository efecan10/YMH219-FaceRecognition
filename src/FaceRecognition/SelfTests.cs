using OpenCvSharp;

namespace Homework;

public static class SelfTests
{
    public static string Summary { get; private set; } = "";
    public static Task Run()
    {
        bool missing = false;
        try { using var absent = new FaceService("missing-model.xml"); } catch (FileNotFoundException) { missing = true; }
        Ui.Require(missing, "Missing model feedback");
        using var service = new FaceService();
        service.Train(FaceService.DemoFolder);
        Ui.Require(service.ClassCount == 2 && service.SampleCount >= 2, "Two demo classes");
        foreach (string name in new[] { "Sentetik-A", "Sentetik-B" })
        {
            using var image = Cv2.ImRead(Path.Combine(FaceService.DemoFolder, name, "portrait.png"));
            var faces = service.Analyze(image);
            Ui.Require(faces.Any(x => x.Label == name), "Training-sample recognition: " + name);
            using var resized = new Mat(); Cv2.Resize(image, resized, new OpenCvSharp.Size(850, 850));
            var altered = service.Analyze(resized);
            Ui.Require(altered.Any(x => x.Label == name), "Resized-sample recognition: " + name);
        }
        using var blank = new Mat(300, 300, MatType.CV_8UC3, Scalar.All(0));
        Ui.Require(service.Detect(blank).Length == 0, "No face");
        bool invalid = false;
        try { service.AddSample(blank, "../escape"); } catch (ArgumentException) { invalid = true; }
        Ui.Require(invalid, "Invalid label");
        Summary = "Native OpenCV load, Haar model, two synthetic classes, training/resized sample recognition, empty image and path validation passed. This is a functional smoke test, not independent accuracy evaluation.";
        return Task.CompletedTask;
    }
}
