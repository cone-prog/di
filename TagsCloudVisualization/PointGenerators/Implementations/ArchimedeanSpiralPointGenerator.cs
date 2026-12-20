using System.Drawing;

namespace TagsCloudVisualization.PointGenerators.Implementations;

public class ArchimedeanSpiralPointGenerator : IPointGenerator
{
    private const int TurnSpacing = 5;
    private const double AngleStep = 0.1;

    public IEnumerable<Point> Generate(Point center)
    {
        var angle = 0.0;
        var maxRadius = Math.Sqrt(Math.Pow(center.X, 2) + Math.Pow(center.Y, 2));

        while (true)
        {
            var radius = TurnSpacing * angle / (2 * Math.PI);
            if (radius > maxRadius)
                yield break;

            var offsetX = (int)Math.Round(radius * Math.Cos(angle));
            var offsetY = (int)Math.Round(radius * Math.Sin(angle));
            var newPoint = new Point(center.X + offsetX, center.Y + offsetY);
            yield return newPoint;
            angle += AngleStep;
        }
    }
}
