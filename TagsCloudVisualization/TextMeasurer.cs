using System.Drawing;

namespace TagsCloudVisualization;

public class TextMeasurer
{
    private const float BaseFontSize = 24;
    public (Size Size, float FontSize) GetSize(string fontName, string word, int count)
    {
        var scale = (float)Math.Sqrt(count);
        var fontSize = BaseFontSize * scale;

        using var bitmap = new Bitmap(1, 1);
        using var graphics = Graphics.FromImage(bitmap);
        using var font = new Font(fontName, fontSize, GraphicsUnit.Pixel);

        var measuredSize = graphics.MeasureString(word, font);

        var width = (int)Math.Ceiling(measuredSize.Width);
        var height = (int)Math.Ceiling(measuredSize.Height);

        return (new Size(width, height), fontSize);
    }
}