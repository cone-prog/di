using Autofac;
using TagsCloudClient;
using TagsCloudVisualization;


var builder = new ContainerBuilder();
builder.RegisterModule<TagsCloudVisualizationModule>();

using var container = builder.Build();
var service = container.Resolve<TagsCloudService>();

var options = ConsoleOptionsReader.Read();
if (options is null)
    return;

var result = service.CreateTagCloud(options);

if (result.Image is null)
{
    foreach (var error in result.Errors!)
        Console.WriteLine(error);
    return;
}

using var image = result.Image;
service.Save(image, options);

Console.WriteLine($"Облако сохранено в {Path.GetFullPath(options.OutputPath)}");