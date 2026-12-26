using System.Drawing;
using TagsCloudVisualization.Colorizers;
using TagsCloudVisualization.Models;
using TagsCloudVisualization.PointGenerators;
using TagsCloudVisualization.Savers;

namespace TagsCloudClient;

public static class ConsoleOptionsReader
{
    public static TagsCloudOptions? Read()
    {
        Console.Write("Введите путь к файлу со словами: ");
        var inputPath = Console.ReadLine()?.Trim().Trim('"') ?? "";

        var options = new TagsCloudOptions { InputPath = inputPath };

        Console.Write($"Папка для сохранения [{options.OutputDirectory}]: ");
        var outputDirectory = Console.ReadLine()?.Trim().Trim('"');

        if (!string.IsNullOrWhiteSpace(outputDirectory))
            options.OutputDirectory = outputDirectory;

        Console.WriteLine("1. Стандартные настройки");
        Console.WriteLine("2. Расширенные настройки");

        string? mode;

        do
        {
            Console.Write("Выберите 1 или 2: ");
            mode = Console.ReadLine()?.Trim();

            if (mode == null)
                return null;

        } while (mode != "1" && mode != "2");

        if (mode == "1")
            return options;

        var settings = GetSettings(options);

        while (true)
        {
            DrawSettings(settings);

            var choice = Console.ReadLine()?.Trim();

            if (choice is "0" or null)
                break;

            if (!int.TryParse(choice, out var index)
                || index < 1 || index > settings.Length)
            {
                Console.WriteLine("Нет такого пункта.");
                continue;
            }

            Console.Write("Введите новое значение: ");
            var value = Console.ReadLine()?.Trim();

            if (!string.IsNullOrEmpty(value))
                settings[index - 1].SetValue(value);
        }

        return options;
    }

    private static Setting[] GetSettings(TagsCloudOptions options)
    {
        return
        [
            new("Алгоритм", () => options.Algorithm, value =>
            {
                if (int.TryParse(value, out var algorithm))
                    options.Algorithm = (Algorithms)algorithm;
            }),

            new("Шрифт", () => options.FontName,
                value => options.FontName = value),

            new("Ширина", () => options.ImageSize.Width, value =>
            {
                if (int.TryParse(value, out var width))
                    options.ImageSize = options.ImageSize with { Width = width };
            }),

            new("Высота", () => options.ImageSize.Height, value =>
            {
                if (int.TryParse(value, out var height))
                    options.ImageSize = options.ImageSize with { Height = height };
            }),

            new("Цвет фона", () => options.BackgroundColor.Name, value =>
            {
                var color = Color.FromName(value);
                if (color.IsKnownColor)
                    options.BackgroundColor = color;
                else
                    Console.WriteLine("Некорректное название цвета.");
            }),

            new("Цвет текста", () => options.TextColor.Name, value =>
            {
                var color = Color.FromName(value);
                if (color.IsKnownColor)
                    options.TextColor = color;
                else
                    Console.WriteLine("Некорректное название цвета.");
            }),

            new("Формат изображения", () => options.ImageFormat, value =>
            {
                if (int.TryParse(value, out var format))
                    options.ImageFormat = (ImageFormats)format;
            }),

            new("Расцветка слов", () => options.ColorAlgorithm, value =>
            {
                if (int.TryParse(value, out var colorAlgorithm))
                    options.ColorAlgorithm = (ColorAlgorithms)colorAlgorithm;
            })
        ];
    }

    private static void DrawSettings(Setting[] settings)
    {
        Console.WriteLine();
        Console.WriteLine("Расширенные настройки");
        Console.WriteLine();

        for (var i = 0; i < settings.Length; i++)
        {
            var setting = settings[i];
            var value = setting.GetValue();

            Console.WriteLine($"{i + 1}. {setting.Name} [{value}]");

            if (value is Enum)
            {
                foreach (var item in Enum.GetValues(value.GetType()))
                    Console.WriteLine($"    {Convert.ToInt32(item)} - {item}");
            }
        }

        Console.WriteLine();
        Console.WriteLine("0. Создать");
        Console.Write("Выберите пункт: ");
    }
}