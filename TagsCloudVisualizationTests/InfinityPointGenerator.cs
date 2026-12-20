using System.Drawing;
using NUnit.Framework;
using TagsCloudVisualization.PointGenerators.Implementations;

namespace TagsCloudVisualizationTests;

public class InfinityPointGeneratorTests
{
    private InfinityPointGenerator sut = new();

    [SetUp]
    public void Setup()
    {
        sut = new InfinityPointGenerator();
    }

    [Test]
    public void Generate_ShouldReturnCenter_WhenFirstPoint()
    {
        var center = new Point(400, 300);

        var firstPoint = sut.Generate(center).First();

        Assert.That(firstPoint, Is.EqualTo(center));
    }

    [Test]
    public void Generate_ShouldKeepPointsInsideImage_WhenCenterIsGiven()
    {
        var center = new Point(400, 300);
        var bounds = new Rectangle(0, 0, 800, 600);

        var points = sut.Generate(center);

        Assert.That(points.All(point => bounds.Contains(point)), Is.True);
    }
}