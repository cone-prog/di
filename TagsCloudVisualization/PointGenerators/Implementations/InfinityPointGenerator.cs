using System.Drawing;

namespace TagsCloudVisualization.PointGenerators.Implementations;

public class InfinityPointGenerator : IPointGenerator
{
    private const int Step = 5;
    private const double InnerScale = 0.5;
    private const double HeightRatio = 0.6;

    public IEnumerable<Point> Generate(Point center)
    {
        yield return center;

        var maxRadius = Math.Min(center.X * 0.8, center.Y * 0.75 / HeightRatio);

        for (var radius = maxRadius; radius >= maxRadius * InnerScale; radius -= Step)
        {
            var offset = (maxRadius - radius) / 2;
            var steps = (int)Math.Ceiling(Math.PI * radius / (2 * Step));

            for (var i = 1; i <= steps; i++)
            {
                var angle = i * Math.PI / (2 * steps);
                var x = (int)Math.Round(offset + radius * Math.Sin(angle));
                var y = (int)Math.Round(radius * HeightRatio * Math.Sin(2 * angle));

                yield return new Point(center.X + x, center.Y - y);
                yield return new Point(center.X - x, center.Y + y);
                yield return new Point(center.X - x, center.Y - y);
                yield return new Point(center.X + x, center.Y + y);
            }
        }
    }
}
