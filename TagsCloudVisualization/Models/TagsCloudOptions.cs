using System.Drawing;
using TagsCloudVisualization.Colorizers;
using TagsCloudVisualization.PointGenerators;
using TagsCloudVisualization.Savers;

namespace TagsCloudVisualization.Models;

public class TagsCloudOptions
{
    public required string InputPath { get; set; }
    public string OutputDirectory { get; set; } = Directory.GetCurrentDirectory();
    public ImageFormats ImageFormat { get; set; } = ImageFormats.Png;
    public string OutputPath => Path.Combine(OutputDirectory, $"cloud.{ImageFormat.ToString().ToLower()}");
    
    public Size ImageSize { get; set; } = new Size(1200, 800);

    public string FontName { get; set; } = "Arial";

    public Color BackgroundColor { get; set; } = Color.White;
    public Color TextColor { get; set; } = Color.Black;
    
    public Algorithms Algorithm { get; set; } = Algorithms.ArchimedeanSpiral;
    public ColorAlgorithms ColorAlgorithm { get; set; } = ColorAlgorithms.Single;

    public IReadOnlyList<string> BoringWords { get; init; } =
    [
        "и", "а", "но", "или", "что", "как", "если", "чтобы",
        "в", "на", "с", "к", "по", "из", "за", "от", "до", "для",
        "я", "ты", "он", "она", "оно", "мы", "вы", "они",
        "это", "тот", "этот", "не", "ни", "же", "бы", "ли", "у", "о", "то"
    ];
}
