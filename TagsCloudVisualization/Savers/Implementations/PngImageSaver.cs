using System.Drawing;
using System.Drawing.Imaging;

namespace TagsCloudVisualization.Savers.Implementations;

public class PngImageSaver : IImageSaver
{
    public void Save(Bitmap image, string outputPath)
    {
        image.Save(outputPath, ImageFormat.Png);
    }
}
