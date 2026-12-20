using System.Drawing;
using TagsCloudVisualization.Models;

namespace TagsCloudVisualization.Colorizers;

public interface ITextColorizer
{
    Color GetColor(PlacedWord word, TagsCloudOptions options);
}