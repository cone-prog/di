using System.Drawing;
using Autofac;
using TagsCloudVisualization;
using TagsCloudVisualization.Colorizers;
using TagsCloudVisualization.Models;
using TagsCloudVisualization.PointGenerators;
using TagsCloudVisualization.Savers;

var builder = new ContainerBuilder();
builder.RegisterModule<TagsCloudVisualizationModule>();

using var container = builder.Build();
var service = container.Resolve<TagsCloudService>();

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
        return;

} while (mode != "1" && mode != "2");

if (mode == "2")
{
    while (true)
    {
        DrawSettings(options);

        var choice = Console.ReadLine();

        if (choice == "0" || choice == null)
            break;

        Console.Write("Введите новое значение: ");
        var value = Console.ReadLine()?.Trim();

        if (string.IsNullOrEmpty(value))
            continue;

        switch (choice)
        {
            case "1":
                if (int.TryParse(value, out var algorithm))
                    options.Algorithm = (Algorithms)algorithm;
                break;

            case "2":
                options.FontName = value;
                break;

            case "3":
                if (int.TryParse(value, out var width))
                    options.ImageSize = new Size(width, options.ImageSize.Height);
                break;

            case "4":
                if (int.TryParse(value, out var height))
                    options.ImageSize = new Size(options.ImageSize.Width, height);
                break;

            case "5":
                options.BackgroundColor = Color.FromName(value);
                break;

            case "6":
                options.TextColor = Color.FromName(value);
                break;

            case "7":
                if (int.TryParse(value, out var format))
                    options.ImageFormat = (ImageFormats)format;
                break;

            case "8":
                if (int.TryParse(value, out var colorAlgorithm))
                    options.ColorAlgorithm = (ColorAlgorithms)colorAlgorithm;
                break;

            default:
                Console.WriteLine("Нет такого пункта");
                break;
        }
    }
}

var result = service.CreateTagCloud(options);

if (!result.Success)
{
    foreach (var error in result.Errors!)
        Console.WriteLine(error);
    return;
}

Console.WriteLine($"Облако сохранено в {Path.GetFullPath(options.OutputPath)}");

static void DrawSettings(TagsCloudOptions options)
{
    Console.WriteLine();
    Console.WriteLine("Расширенные настройки");
    Console.WriteLine();

    Console.WriteLine($"1. Алгоритм [{options.Algorithm}]");

    foreach (var algorithm in Enum.GetValues<Algorithms>())
        Console.WriteLine($"    {(int)algorithm} - {algorithm}");

    Console.WriteLine($"2. Шрифт [{options.FontName}]");
    Console.WriteLine($"3. Ширина [{options.ImageSize.Width}]");
    Console.WriteLine($"4. Высота [{options.ImageSize.Height}]");
    Console.WriteLine($"5. Цвет фона [{options.BackgroundColor.Name}]");
    Console.WriteLine($"6. Цвет текста [{options.TextColor.Name}]");
    Console.WriteLine($"7. Формат изображения [{options.ImageFormat}]");

    foreach (var format in Enum.GetValues<ImageFormats>())
        Console.WriteLine($"   {(int)format} - {format}");

    Console.WriteLine($"8. Расцветка слов [{options.ColorAlgorithm}]");

    foreach (var colorAlgorithm in Enum.GetValues<ColorAlgorithms>())
        Console.WriteLine($"    {(int)colorAlgorithm} - {colorAlgorithm}");

    Console.WriteLine();
    Console.WriteLine("0. Создать");
    Console.Write("Выберите пункт: ");
}

