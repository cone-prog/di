using System.Drawing;

namespace TagsCloudVisualization.Savers;

public interface IImageSaver
{
    void Save(Bitmap image, string outputPath);
}
