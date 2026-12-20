using NUnit.Framework;
using TagsCloudVisualization;
using TagsCloudVisualization.Filters;
using TagsCloudVisualization.Models;

namespace TagsCloudVisualizationTests;

public class WordFilterTests
{
    private WordFilter sut = new();
    
    [SetUp]
    public void Setup()
    {
        sut = new WordFilter();
    }

    [Test]
    public void Apply_ShouldRemoveBoringWords_WhenTheyExist()
    {
        var options = new TagsCloudOptions { InputPath = "" };
        var words = new[] { "кот", "и", "собака", "на", "улице" };

        var result = sut.Apply(words, options);

        Assert.That(result, Is.EqualTo(new[] { "кот", "собака", "улице" }));
    }

    [Test]
    public void Apply_ShouldIgnoreCase_WhenWordsHaveDifferentCase()
    {
        var options = new TagsCloudOptions
        {
            InputPath = "",
            BoringWords = ["кот", "но"]
        };
        var words = new[] { "Это", "Кот", "НО", "собака" };

        var result = sut.Apply(words, options);

        Assert.That(result, Is.EqualTo(new[] { "Это", "собака" }));
    }
}
