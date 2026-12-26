using TagsCloudVisualization.Filters;
using TagsCloudVisualization.Models;
using TagsCloudVisualization.Modifiers;

namespace TagsCloudVisualization;

public class WordPreparer(TextMeasurer textMeasurer, IEnumerable<IFilter> filters, IEnumerable<IWordModifier> wordModifiers)
{
    public IEnumerable<MeasuredWord> Prepare(IEnumerable<string> words, TagsCloudOptions options)
    {
        words = wordModifiers.Aggregate(words, (current, modifier) => current.Select(modifier.Apply));

        words = filters.Aggregate(words, (current, filter) => filter.Apply(current, options));

        foreach (var group in words.GroupBy(word => word))
        {
            var (size, fontSize) = textMeasurer.GetSize(
                options.FontName, group.Key, group.Count());

            yield return new MeasuredWord(group.Key, size, fontSize);
        }
    }
}
