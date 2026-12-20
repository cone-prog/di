using NUnit.Framework;
using TagsCloudVisualization;

namespace TagsCloudVisualizationTests;

public class TextMeasurerTests
{
    private TextMeasurer sut = new();

    [SetUp]
    public void Setup()
    {
        sut = new TextMeasurer();
    }

    [Test]
    public void GetSize_ShouldReturnBaseFontSize_WhenCountIsOne()
    {
        var result = sut.GetSize("Arial", "test", 1);

        Assert.That(result.FontSize, Is.EqualTo(24));
    }

    [Test]
    public void GetSize_ShouldIncreaseFontSize_WhenCountIncreases()
    {
        var small = sut.GetSize("Arial", "test", 1);
        var large = sut.GetSize("Arial", "test", 4);

        Assert.That(large.FontSize, Is.GreaterThan(small.FontSize));
        Assert.That(large.Size.Width, Is.GreaterThan(small.Size.Width));
        Assert.That(large.Size.Height, Is.GreaterThan(small.Size.Height));
    }

    [Test]
    public void GetSize_ShouldIncreaseWidth_WhenWordIsLonger()
    {
        var shortWord = sut.GetSize("Arial", "test", 1);
        var longWord = sut.GetSize("Arial", "testtest", 1);

        Assert.That(longWord.Size.Width, Is.GreaterThan(shortWord.Size.Width));
    }
}