using System.Drawing;
using System.Drawing.Imaging;

namespace TagsCloudVisualization.Savers.Implementations;

public class JpegImageSaver : IImageSaver
{
    public void Save(Bitmap image, string outputPath)
    {
        image.Save(outputPath, ImageFormat.Jpeg);
    }
}
