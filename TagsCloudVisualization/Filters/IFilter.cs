using TagsCloudVisualization.Models;

namespace TagsCloudVisualization.Filters;

public interface IFilter
{
    IEnumerable<string> Apply(IEnumerable<string> words, TagsCloudOptions options);
}
