using System.Drawing;

namespace TagsCloudVisualization.PointGenerators.Implementations;

public class HeartPointGenerator : IPointGenerator
{
    private const double GoldenAngle = 2.4;
    
    public IEnumerable<Point> Generate(Point center)
    {
        yield return center;

        var radius = Math.Min(center.X * 0.5, center.Y * 0.6);

        for (var r = radius; r > 0; r -= 5)
        {
            for (var i = 0; i < 100; i++)
            {
                var angle = i * GoldenAngle;

                var x = Math.Sin(angle);
                var y = Math.Cos(angle) + 1.2 * Math.Sqrt(Math.Abs(x)) - 0.4;

                var offsetX = (int)(1.6 * r * x);
                var offsetY = (int)(r * y);

                yield return new Point(center.X + offsetX, center.Y - offsetY);
            }
        }
    }
}