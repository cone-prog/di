using Autofac.Features.Indexed;

namespace TagsCloudVisualization.FileReaders;

public class FileReaderFactory(IIndex<string, IFileReader> readers)
{
    public IFileReader? Create(string fileExtension)
    {
        return readers.TryGetValue(fileExtension.ToLowerInvariant(), out var reader)
            ? reader
            : null;
    }
}
