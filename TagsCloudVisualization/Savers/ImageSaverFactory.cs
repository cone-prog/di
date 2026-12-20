using Autofac.Features.Indexed;

namespace TagsCloudVisualization.Savers;

public class ImageSaverFactory(IIndex<ImageFormats, IImageSaver> savers)
{
    public IImageSaver Create(ImageFormats format)
    {
        return savers[format];
    }
}
