using Corrida.Core.Domain;

namespace Corrida.Core.Race;

public sealed record Standing(int Position, TeamId Team, int LapsCompleted, double TotalTimeSeconds, double? GapToLeaderSeconds, RetirementReason? Retirement);

public static class Standings
{
    public static IReadOnlyList<Standing> Of(RaceState state)
    {
        ArgumentNullException.ThrowIfNull(state);

        var ranked = state.Entries
            .OrderBy(entry => entry.IsRunning ? 0 : 1)
            .ThenByDescending(entry => entry.LapsCompleted)
            .ThenBy(entry => entry.TotalTimeSeconds)
            .ThenBy(entry => entry.GridPosition)
            .ToList();

        if (ranked.Count == 0)
        {
            return Array.Empty<Standing>();
        }

        var leader = ranked[0];

        return Array.AsReadOnly(ranked
            .Select((entry, index) => ToStanding(entry, index + 1, leader))
            .ToArray());
    }

    private static Standing ToStanding(CarEntry entry, int position, CarEntry leader) =>
        new(position, entry.Id, entry.LapsCompleted, entry.TotalTimeSeconds, GapTo(entry, leader), entry.Retirement);

    private static double? GapTo(CarEntry entry, CarEntry leader) =>
        entry.IsRunning && entry.LapsCompleted == leader.LapsCompleted
            ? entry.TotalTimeSeconds - leader.TotalTimeSeconds
            : null;
}
