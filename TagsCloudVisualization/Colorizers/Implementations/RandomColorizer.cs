using System.Drawing;
using TagsCloudVisualization.Models;

namespace TagsCloudVisualization.Colorizers.Implementations;

public class RandomColorizer : ITextColorizer
{
    private static readonly Color[] Colors =
    {
        Color.Red,
        Color.Blue,
        Color.Green,
        Color.DarkOrange,
        Color.Purple
    };

    public Color GetColor(PlacedWord word, TagsCloudOptions options)
    {
        Color color;

        do
        {
            var index = Random.Shared.Next(Colors.Length);
            color = Colors[index];
        }
        while (color.ToArgb() == options.BackgroundColor.ToArgb());

        return color;
    }
}