using Corrida.Core.Domain;
using Corrida.Core.Rules;

namespace Corrida.Core.Race;

public sealed record ScoreLine(int Position, TeamId Team, bool Finished, int PositionPoints, double ResourcePoints);

public static class RaceScoring
{
    public static IReadOnlyList<ScoreLine> Score(RaceState state)
    {
        ArgumentNullException.ThrowIfNull(state);

        if (!state.IsFinished)
        {
            throw new InvalidOperationException("The race is not finished; only a finished race can be scored.");
        }

        return Array.AsReadOnly(Standings.Of(state)
            .Select(standing => ToLine(standing, state))
            .ToArray());
    }

    public static double ResourcePoints(Car car, RulesTable rules)
    {
        ArgumentNullException.ThrowIfNull(car);
        ArgumentNullException.ThrowIfNull(rules);

        return car.Resources.FuelLiters * rules.FuelPointsPerLiter
            + car.Resources.Stock.Total * rules.SpareSetPoints
            + car.Mounted.RemainingLife * rules.MountedSetPoints;
    }

    private static ScoreLine ToLine(Standing standing, RaceState state)
    {
        if (standing.Retirement is not null)
        {
            return new ScoreLine(standing.Position, standing.Team, false, 0, 0);
        }

        var car = state.Entry(standing.Team).Car;

        return new ScoreLine(
            standing.Position,
            standing.Team,
            true,
            state.Rules.PointsForPosition(standing.Position),
            ResourcePoints(car, state.Rules));
    }
}
