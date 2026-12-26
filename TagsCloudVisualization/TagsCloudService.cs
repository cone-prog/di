using System.Drawing;
using TagsCloudVisualization.FileReaders;
using TagsCloudVisualization.Models;
using TagsCloudVisualization.PointGenerators;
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
    public (Bitmap? Image, List<string>? Errors) CreateTagCloud(TagsCloudOptions options)
    {
        var validationResults = validator.Validate(options);
        if (validationResults.Any())
            return (null, validationResults);

        var reader = fileReaderFactory.Create(Path.GetExtension(options.InputPath));
        if (reader is null)
            return (null, ["Неподдерживаемый формат исходного файла"]);
        
        var words = reader.ReadFromFile(options.InputPath);
        var measuredWords = wordPreparer.Prepare(words, options);
        
        var generator = pointGeneratorFactory.Create(options.Algorithm);

        var center = new Point(
            options.ImageSize.Width / 2,
            options.ImageSize.Height / 2);

        var points = generator.Generate(center);

        var placedWords = layouter.PutTags(measuredWords, points, options.ImageSize).ToList();
        if (placedWords.Count == 0)
            return (null, ["Не поместилось ни одного слова. Скорректируйте размер изображения"]);
        
        var image = new Bitmap(options.ImageSize.Width, options.ImageSize.Height);
        renderer.Draw(image, placedWords, options);
        
        return (image, null);
    }
    
    public void Save(Bitmap image, TagsCloudOptions options)
    {
        var saver = imageSaverFactory.Create(options.ImageFormat);
        saver.Save(image, options.OutputPath);
    }
}
