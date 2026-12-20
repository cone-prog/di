namespace TagsCloudVisualization.FileReaders.Implementations;

public class TxtFileReader : IFileReader
{
    public IEnumerable<string> ReadFromFile(string filePath)
    {
        return File.ReadLines(filePath)
            .Select(line => line.Trim())
            .Where(word => word.Length > 0);
    }
}