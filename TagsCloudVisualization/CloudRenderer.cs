using System.Drawing;
using TagsCloudVisualization.Colorizers;
using TagsCloudVisualization.Models;

namespace TagsCloudVisualization.Renderers;

public class CloudRenderer(ColorizerFactory colorizerFactory)
{
    public void Draw(Bitmap image, IEnumerable<PlacedWord> placedWords, TagsCloudOptions options)
    {
        var colorizer = colorizerFactory.Create(options.ColorAlgorithm);
        using var graphics = Graphics.FromImage(image);

        graphics.Clear(options.BackgroundColor);

        foreach (var word in placedWords)
        {
            var color = colorizer.GetColor(word, options);

            using var brush = new SolidBrush(color);
            using var font = new Font(options.FontName, word.FontSize, GraphicsUnit.Pixel);

            graphics.DrawString(word.Value, font, brush, word.Bounder.Location);
        }
    }
}
