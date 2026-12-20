using System.Drawing;
using TagsCloudVisualization.FileReaders;
using TagsCloudVisualization.Models;
using TagsCloudVisualization.PointGenerators;
using TagsCloudVisualization.Renderers;
using TagsCloudVisualization.Savers;

namespace TagsCloudVisualization;

public class TagsCloudService(
    FileReaderFactory fileReaderFactory,
    PointGeneratorFactory pointGeneratorFactory,
    TagsCloudLayouter layouter,
    WordPreparer wordPreparer,
    CloudRenderer renderer,
    ImageSaverFactory imageSaverFactory,
    TagsCloudOptionsValidator validator)
{
    public (bool Success, List<string>? Errors) CreateTagCloud(TagsCloudOptions options)
    {
        var validationResults = validator.Validate(options);
        if (validationResults.Any())
            return (false, validationResults);

        var reader = fileReaderFactory.Create(Path.GetExtension(options.InputPath));
        var words = reader.ReadFromFile(options.InputPath);
        var measuredWords = wordPreparer.Prepare(words, options);
        
        var generator = pointGeneratorFactory.Create(options.Algorithm);

        var center = new Point(
            options.ImageSize.Width / 2,
            options.ImageSize.Height / 2);

        var points = generator.Generate(center);

        var placedWords = layouter.PutTags(measuredWords, points, options.ImageSize);

        using var image = new Bitmap(options.ImageSize.Width, options.ImageSize.Height);
        renderer.Draw(image, placedWords, options);

        var saver = imageSaverFactory.Create(options.ImageFormat);
        saver.Save(image, options.OutputPath);

        return (true, null);
    }
}
