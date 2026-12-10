using Corrida.Core.Domain;

namespace Corrida.Core.Race;

public interface IRandomSource
{
    int NextInt(int minInclusive, int maxExclusive);
    double NextDouble();
}

public sealed class SeededRandom : IRandomSource
{
    private readonly Random _random;

    public SeededRandom(int seed)
    {
        _random = new Random(seed);
    }

    public int NextInt(int minInclusive, int maxExclusive) => _random.Next(minInclusive, maxExclusive);

    public double NextDouble() => _random.NextDouble();
}

public static class Grid
{
    public static IReadOnlyList<TeamId> Draw(IReadOnlyList<TeamId> teams, IRandomSource random)
    {
        ArgumentNullException.ThrowIfNull(teams);
        ArgumentNullException.ThrowIfNull(random);

        if (teams.Count == 0)
        {
            throw new ArgumentException("A grid needs at least one team.", nameof(teams));
        }

        if (teams.Distinct().Count() != teams.Count)
        {
            throw new ArgumentException("Team ids in a grid must be unique.", nameof(teams));
        }

        var grid = teams.ToArray();
        for (var i = grid.Length - 1; i >= 1; i--)
        {
            var j = random.NextInt(0, i + 1);
            (grid[i], grid[j]) = (grid[j], grid[i]);
        }

        return grid;
    }
}
