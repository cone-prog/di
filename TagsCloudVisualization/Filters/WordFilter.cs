using TagsCloudVisualization.Models;

namespace TagsCloudVisualization.Filters;

public class WordFilter : IFilter
{
    public IEnumerable<string> Apply(IEnumerable<string> words, TagsCloudOptions options)
    {
        var excludedWords = options.BoringWords.ToHashSet(StringComparer.OrdinalIgnoreCase);
        return words.Where(word => !excludedWords.Contains(word));
    }
}
