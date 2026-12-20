using System.Drawing;
using TagsCloudVisualization.Models;

namespace TagsCloudVisualization.Colorizers.Implementations;

public class FrequencyColorizer : ITextColorizer
{
    private const float Scale = 48;

    public Color GetColor(PlacedWord word, TagsCloudOptions options)
    {
        var color = options.TextColor;
        var opacity = word.FontSize / (Scale + word.FontSize);
        var alpha = (int)(color.A * opacity);

        return Color.FromArgb(alpha, color);
    }
}
