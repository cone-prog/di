using Autofac.Features.Indexed;

namespace TagsCloudVisualization.Colorizers;

public class ColorizerFactory(IIndex<ColorAlgorithms, ITextColorizer> colorizers)
{
    public ITextColorizer Create(ColorAlgorithms algorithm)
    {
        return colorizers[algorithm];
    }
}
