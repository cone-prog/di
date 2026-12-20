using System.Drawing;
using TagsCloudVisualization.Models;
using TagsCloudVisualization.PointGenerators;

namespace TagsCloudVisualization;

public class TagsCloudLayouter
{
    public IEnumerable<PlacedWord> PutTags(
        IEnumerable<MeasuredWord> words,
        IEnumerable<Point> points,
        Size imageSize)
    {
        var imageBounds = new Rectangle(Point.Empty, imageSize);
        var placedWords = new List<PlacedWord>();

        foreach (var word in words.OrderByDescending(w => w.FontSize))
        {
            foreach (var point in points)
            {
                var bounder = new Rectangle(
                    point.X - word.Size.Width / 2,
                    point.Y - word.Size.Height / 2,
                    word.Size.Width,
                    word.Size.Height);

                if (!imageBounds.Contains(bounder))
                    continue;

                if (placedWords.Any(w => w.Bounder.IntersectsWith(bounder)))
                    continue;

                placedWords.Add(new PlacedWord(word.Value, bounder, word.FontSize));
                break;
            }
        }

        return placedWords;
    }
}
