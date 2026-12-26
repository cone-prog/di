using Autofac;
using TagsCloudVisualization.Colorizers;
using TagsCloudVisualization.Colorizers.Implementations;
using TagsCloudVisualization.FileReaders;
using TagsCloudVisualization.FileReaders.Implementations;
using TagsCloudVisualization.Filters;
using TagsCloudVisualization.Modifiers;
using TagsCloudVisualization.PointGenerators;
using TagsCloudVisualization.PointGenerators.Implementations;
using TagsCloudVisualization.Savers;
using TagsCloudVisualization.Savers.Implementations;

namespace TagsCloudVisualization;

public class TagsCloudVisualizationModule : Module
{
    private const string TxtExtension = ".txt";
    
    protected override void Load(ContainerBuilder builder)
    {
        #region Factories

        builder.RegisterType<FileReaderFactory>();
        builder.RegisterType<PointGeneratorFactory>();
        builder.RegisterType<ColorizerFactory>();
        builder.RegisterType<ImageSaverFactory>();

        #endregion

        #region Colorizers

        builder.RegisterType<SingleColorizer>()
            .Keyed<ITextColorizer>(ColorAlgorithms.Single);

        builder.RegisterType<RandomColorizer>()
            .Keyed<ITextColorizer>(ColorAlgorithms.Random);

        builder.RegisterType<FrequencyColorizer>()
            .Keyed<ITextColorizer>(ColorAlgorithms.Frequency);

        #endregion

        #region Algorithms

        builder.RegisterType<ArchimedeanSpiralPointGenerator>()
            .Keyed<IPointGenerator>(Algorithms.ArchimedeanSpiral);

        builder.RegisterType<HeartPointGenerator>()
            .Keyed<IPointGenerator>(Algorithms.Heart);

        builder.RegisterType<InfinityPointGenerator>()
            .Keyed<IPointGenerator>(Algorithms.Infinity);

        #endregion

        #region ImageSavers

        builder.RegisterType<PngImageSaver>()
            .Keyed<IImageSaver>(ImageFormats.Png);

        builder.RegisterType<JpegImageSaver>()
            .Keyed<IImageSaver>(ImageFormats.Jpg);

        builder.RegisterType<BmpImageSaver>()
            .Keyed<IImageSaver>(ImageFormats.Bmp);

        #endregion

        builder.RegisterType<TagsCloudOptionsValidator>();

        builder.RegisterType<TxtFileReader>()
            .Keyed<IFileReader>(TxtExtension);

        builder.RegisterType<LowerCaseModifier>().As<IWordModifier>().InstancePerLifetimeScope();
        builder.RegisterType<WordFilter>().As<IFilter>().InstancePerLifetimeScope();
        builder.RegisterType<CloudRenderer>().InstancePerLifetimeScope();
        builder.RegisterType<WordPreparer>().InstancePerLifetimeScope();
        builder.RegisterType<TagsCloudLayouter>().InstancePerLifetimeScope();
        builder.RegisterType<TextMeasurer>().InstancePerLifetimeScope();
        builder.RegisterType<TagsCloudService>();
    }
}
