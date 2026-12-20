using Autofac.Features.Indexed;

namespace TagsCloudVisualization.FileReaders;

public class FileReaderFactory(IIndex<string, IFileReader> readers)
{
    public IFileReader Create(string fileExtension)
    {
        return readers[fileExtension];
    }
}
