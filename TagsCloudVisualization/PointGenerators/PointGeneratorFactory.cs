using Autofac.Features.Indexed;

namespace TagsCloudVisualization.PointGenerators;

public class PointGeneratorFactory(IIndex<Algorithms, IPointGenerator> generators)
{
    public IPointGenerator Create(Algorithms algorithm)
    {
        return generators[algorithm];
    }
}
