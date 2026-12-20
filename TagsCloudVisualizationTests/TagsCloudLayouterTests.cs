using System.Drawing;
using NUnit.Framework;
using TagsCloudVisualization;
using TagsCloudVisualization.Models;

namespace TagsCloudVisualizationTests;

public class TagsCloudLayouterTests
{
    private TagsCloudLayouter sut = new();

    [SetUp]
    public void Setup()
    {
        sut = new TagsCloudLayouter();
    }

    [Test]
    public void PutTags_ShouldReturnEmpty_WhenNoWords()
    {
        var words = Array.Empty<MeasuredWord>();
        var points = new[] { new Point(400, 300) };
        var imageSize = new Size(800, 600);

        var result = sut.PutTags(words, points, imageSize);

        Assert.That(result, Is.Empty);
    }

    [Test]
    public void PutTags_ShouldSkipWord_WhenOutsideImage()
    {
        var words = new[]
        {
            new MeasuredWord("test", new Size(100, 50), 20)
        };
        var points = new[] { new Point(10, 10) };
        var imageSize = new Size(800, 600);

        var result = sut.PutTags(words, points, imageSize);

        Assert.That(result, Is.Empty);
    }

    [Test]
    public void PutTags_ShouldNotOverlap_WhenTwoWords()
    {
        var words = new[]
        {
            new MeasuredWord("test", new Size(100, 30), 20),
            new MeasuredWord("word", new Size(80, 20), 15)
        };
        var points = new[] { new Point(400, 300), new Point(600, 300) };
        var imageSize = new Size(800, 600);

        var result = sut.PutTags(words, points, imageSize).ToList();

        Assert.That(result, Has.Count.EqualTo(2));
        Assert.That(result[0].Bounder.IntersectsWith(result[1].Bounder), Is.False);
    }
}