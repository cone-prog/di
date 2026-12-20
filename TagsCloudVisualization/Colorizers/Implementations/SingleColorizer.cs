using System.Drawing;
using TagsCloudVisualization.Models;

namespace TagsCloudVisualization.Colorizers.Implementations;

public class SingleColorizer : ITextColorizer
{
    public Color GetColor(PlacedWord word, TagsCloudOptions options)
    {
        return options.TextColor;
    }
}