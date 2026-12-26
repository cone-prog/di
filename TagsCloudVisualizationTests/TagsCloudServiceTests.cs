using System.Drawing;
using Autofac;
using NUnit.Framework;
using TagsCloudVisualization;
using TagsCloudVisualization.Models;
using TagsCloudVisualization.Savers;

namespace TagsCloudVisualizationTests;

public class TagsCloudServiceTests
{
    private TagsCloudService sut;
    private IContainer container;
    private DirectoryInfo directory;
    private string inputPath;

    [SetUp]
    public void Setup()
    {
        var builder = new ContainerBuilder();
        builder.RegisterModule<TagsCloudVisualizationModule>();

        container = builder.Build();
        sut = container.Resolve<TagsCloudService>();

        directory = Directory.CreateTempSubdirectory();
        inputPath = Path.Combine(directory.FullName, "words.txt");

        File.WriteAllLines(inputPath, ["кот", "собака", "кот", "дом"]);
    }

    [TearDown]
    public void TearDown()
    {
        container.Dispose();
        directory.Delete(true);
    }

    [Test]
    public void CreateTagCloud_ShouldReturnErrors_WhenOptionsAreInvalid()
    {
        var options = new TagsCloudOptions
        {
            InputPath = inputPath,
            OutputDirectory = directory.FullName,
            ImageSize = new Size(-100, 100)
        };

        var result = sut.CreateTagCloud(options);

        Assert.That(result.Image, Is.Null);
        Assert.That(result.Errors, Is.Not.Empty);
        Assert.That(File.Exists(options.OutputPath), Is.False);
    }

    [Test]
    public void CreateTagCloud_ShouldReturnError_WhenFormatIsNotSupported()
    {
        var options = new TagsCloudOptions
        {
            InputPath = inputPath,
            OutputDirectory = directory.FullName,
            ImageFormat = (ImageFormats)999
        };

        var result = sut.CreateTagCloud(options);

        Assert.That(result.Image, Is.Null);
        Assert.That(result.Errors,
            Does.Contain("Неподдерживаемый формат изображения."));
        Assert.That(directory.GetFiles("cloud.*"), Is.Empty);
    }

    [Test]
    public void CreateTagCloud_ShouldCreateImage_WhenOptionsAreValid()
    {
        var options = new TagsCloudOptions
        {
            InputPath = inputPath,
            OutputDirectory = directory.FullName,
            ImageFormat = ImageFormats.Png,
            ImageSize = new Size(800, 600)
        };

        var result = sut.CreateTagCloud(options);
        using var image = result.Image;
        
        Assert.That(image, Is.Not.Null);
        Assert.That(result.Errors, Is.Null);

        sut.Save(image, options);
        using var saved = new Bitmap(options.OutputPath);
        Assert.That(saved.Size, Is.EqualTo(options.ImageSize));
    }
}