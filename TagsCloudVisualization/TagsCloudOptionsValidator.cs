using TagsCloudVisualization.Models;

namespace TagsCloudVisualization;

public class TagsCloudOptionsValidator
{
    public List<string> Validate(TagsCloudOptions options)
    {
        var errors = new List<string>();

        if (string.IsNullOrWhiteSpace(options.InputPath))
            errors.Add("Не указан путь к исходному файлу.");
        else if (!File.Exists(options.InputPath))
            errors.Add("Исходный файл не найден.");

        if (string.IsNullOrWhiteSpace(options.OutputDirectory))
            errors.Add("Не указана папка для сохранения изображения.");
        else if (!Directory.Exists(options.OutputDirectory))
            errors.Add("Папка для сохранения изображения не найдена.");

        if (options.ImageSize.Width <= 0 || options.ImageSize.Height <= 0)
            errors.Add("Размеры изображения должны быть положительными.");

        if (string.IsNullOrWhiteSpace(options.FontName))
            errors.Add("Не указано название шрифта.");

        if (!Enum.IsDefined(options.Algorithm))
            errors.Add("Неизвестный алгоритм построения облака.");

        if (!Enum.IsDefined(options.ColorAlgorithm))
            errors.Add("Неизвестный алгоритм выбора цвета.");

        if (!Enum.IsDefined(options.ImageFormat))
            errors.Add("Неподдерживаемый формат изображения.");

        return errors;
    }
}
