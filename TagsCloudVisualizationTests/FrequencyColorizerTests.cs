using System.Drawing;
using NUnit.Framework;
using TagsCloudVisualization;
using TagsCloudVisualization.Colorizers.Implementations;
using TagsCloudVisualization.Models;

namespace TagsCloudVisualizationTests;

public class FrequencyColorizerTests
{
    private FrequencyColorizer sut;

    [SetUp]
    public void Setup()
    {
        sut = new FrequencyColorizer();
    }
    
    [Test]
    public void GetColor_ShouldIncreaseAlpha_WhenFontSizeIncreases()
    {
        var options = new TagsCloudOptions
        {
            InputPath = "",
        };

        var smallWord = new PlacedWord("test", Rectangle.Empty, 10);
        var largeWord = new PlacedWord("test", Rectangle.Empty, 50);

        var smallColor = sut.GetColor(smallWord, options);
        var largeColor = sut.GetColor(largeWord, options);

        Assert.That(largeColor.A, Is.GreaterThan(smallColor.A));
    }

    [Test]
    public void GetColor_ShouldKeepRgb_WhenAlphaChanges()
    {
        var options = new TagsCloudOptions
        {
            InputPath = "",
            TextColor = Color.Red
        };

        var word = new PlacedWord("test", Rectangle.Empty, 20);

        var color = sut.GetColor(word, options);

        Assert.That(color.R, Is.EqualTo(options.TextColor.R));
        Assert.That(color.G, Is.EqualTo(options.TextColor.G));
        Assert.That(color.B, Is.EqualTo(options.TextColor.B));
    }

    [Test]
    public void GetColor_ShouldReturnHalfAlpha_WhenFontSizeIs48()
    {
        var options = new TagsCloudOptions
        {
            InputPath = "",
        };

        var word = new PlacedWord("test", Rectangle.Empty, 48);

        var color = sut.GetColor(word, options);

        Assert.That(color.A, Is.EqualTo(127));
    }
}