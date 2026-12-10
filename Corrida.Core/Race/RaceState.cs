using System.Collections.ObjectModel;
using Corrida.Core.Domain;
using Corrida.Core.Rules;

namespace Corrida.Core.Race;

public enum RetirementReason { OutOfFuel, Accident }

public sealed record TeamIncident(double TimePenaltySeconds = 0, double ExtraWear = 0, bool ScrapMountedWheels = false, RetirementReason? Retire = null)
{
    public static TeamIncident None { get; } = new();

    public TeamIncident Combine(TeamIncident other)
    {
        ArgumentNullException.ThrowIfNull(other);

        return new TeamIncident(
            TimePenaltySeconds + other.TimePenaltySeconds,
            ExtraWear + other.ExtraWear,
            ScrapMountedWheels || other.ScrapMountedWheels,
            Retire ?? other.Retire);
    }
}

public sealed record RoundModifiers(TrackConditions? Conditions, IReadOnlyDictionary<TeamId, TeamIncident> Incidents)
{
    public static RoundModifiers None { get; } = new(null, new Dictionary<TeamId, TeamIncident>());

    public IReadOnlyDictionary<TeamId, TeamIncident> Incidents { get; init; } =
        new ReadOnlyDictionary<TeamId, TeamIncident>(
            new Dictionary<TeamId, TeamIncident>(Incidents ?? throw new ArgumentNullException(nameof(Incidents))));
}

public sealed record RaceSetup(RulesTable Rules, IReadOnlyList<TeamIdentity> Teams, TrackConditions StartingConditions)
{
    public RulesTable Rules { get; init; } = Rules ?? throw new ArgumentNullException(nameof(Rules));

    public IReadOnlyList<TeamIdentity> Teams { get; init; } =
        Array.AsReadOnly((Teams ?? throw new ArgumentNullException(nameof(Teams))).ToArray());
}

public sealed record CarEntry(TeamIdentity Team, Car Car, int GridPosition, int LapsCompleted, double TotalTimeSeconds, double LastLapSeconds, int PitStops, RetirementReason? Retirement)
{
    public TeamIdentity Team { get; init; } = Team ?? throw new ArgumentNullException(nameof(Team));

    public Car Car { get; init; } = Car ?? throw new ArgumentNullException(nameof(Car));

    public TeamId Id => Team.Id;

    public bool IsRunning => Retirement is null;
}

public sealed class RaceState
{
    private readonly RulesTable _rules;
    private readonly TrackConditions _baseConditions;
    private readonly TrackConditions _conditions;
    private readonly int _lapsCompleted;
    private readonly IReadOnlyList<CarEntry> _entries;

    private RaceState(RulesTable rules, TrackConditions baseConditions, TrackConditions conditions, int lapsCompleted, IReadOnlyList<CarEntry> entries)
    {
        _rules = rules;
        _baseConditions = baseConditions;
        _conditions = conditions;
        _lapsCompleted = lapsCompleted;
        _entries = Array.AsReadOnly(entries.ToArray());
    }

    public RulesTable Rules => _rules;

    public TrackConditions BaseConditions => _baseConditions;

    public TrackConditions Conditions => _conditions;

    public int LapsCompleted => _lapsCompleted;

    public int TotalLaps => _rules.TotalLaps;

    public IReadOnlyList<CarEntry> Entries => _entries;

    public bool IsFinished => _lapsCompleted >= TotalLaps || !_entries.Any(entry => entry.IsRunning);

    public static RaceState Start(RaceSetup setup, IReadOnlyList<TeamId> gridOrder)
    {
        ArgumentNullException.ThrowIfNull(setup);
        ArgumentNullException.ThrowIfNull(gridOrder);

        if (setup.Rules.TotalLaps < 1)
        {
            throw new ArgumentException("A race needs at least one lap.", nameof(setup));
        }

        var teams = IndexTeams(setup);
        RequireGridPermutation(gridOrder, teams);

        var entries = gridOrder
            .Select((id, index) => StartingEntry(teams[id], index + 1, setup.Rules))
            .ToList();

        return new RaceState(setup.Rules, setup.StartingConditions, setup.StartingConditions, 0, entries);
    }

    public CarEntry Entry(TeamId team) =>
        _entries.FirstOrDefault(entry => entry.Id == team)
        ?? throw new ArgumentException($"Team {team} is not in this race.", nameof(team));

    public RaceState NextRound(IReadOnlyDictionary<TeamId, BoxOrder> orders) =>
        NextRound(orders, RoundModifiers.None);

    public RaceState NextRound(IReadOnlyDictionary<TeamId, BoxOrder> orders, RoundModifiers modifiers)
    {
        ArgumentNullException.ThrowIfNull(orders);
        ArgumentNullException.ThrowIfNull(modifiers);

        if (IsFinished)
        {
            throw new InvalidOperationException("The race is finished; no further round can run.");
        }

        RequireValidOrders(orders);
        RequireKnownTeams(modifiers.Incidents.Keys);

        var conditions = modifiers.Conditions ?? _baseConditions;
        var entries = _entries
            .Select(entry => RunRound(entry, orders, modifiers.Incidents, conditions))
            .ToList();

        return new RaceState(_rules, _baseConditions, conditions, _lapsCompleted + 1, entries);
    }

    private static Dictionary<TeamId, TeamIdentity> IndexTeams(RaceSetup setup)
    {
        if (setup.Teams.Count == 0)
        {
            throw new ArgumentException("A race needs at least one team.", nameof(setup));
        }

        var teams = new Dictionary<TeamId, TeamIdentity>(setup.Teams.Count);
        foreach (var team in setup.Teams)
        {
            if (!teams.TryAdd(team.Id, team))
            {
                throw new ArgumentException($"Team id {team.Id} appears more than once.", nameof(setup));
            }
        }

        return teams;
    }

    private static void RequireGridPermutation(IReadOnlyList<TeamId> gridOrder, IReadOnlyDictionary<TeamId, TeamIdentity> teams)
    {
        if (gridOrder.Count != teams.Count)
        {
            throw new ArgumentException("The grid order must list every team exactly once.", nameof(gridOrder));
        }

        var seen = new HashSet<TeamId>();
        foreach (var id in gridOrder)
        {
            if (!teams.ContainsKey(id) || !seen.Add(id))
            {
                throw new ArgumentException($"The grid order is not a permutation of the team ids: {id}.", nameof(gridOrder));
            }
        }
    }

    private static CarEntry StartingEntry(TeamIdentity team, int gridPosition, RulesTable rules)
    {
        var car = new Car(
            WheelSet.New(rules.StartingWheelType),
            new CarResources(rules.StartingFuelLiters, WheelStock.Of(rules.StartingStock)),
            rules.StartingEffort);

        return new CarEntry(team, car, gridPosition, 0, (gridPosition - 1) * rules.GridGapSeconds, 0, 0, null);
    }

    private void RequireValidOrders(IReadOnlyDictionary<TeamId, BoxOrder> orders)
    {
        foreach (var (team, order) in orders)
        {
            var entry = Entry(team);
            if (!entry.IsRunning)
            {
                throw new ArgumentException($"Team {team} is retired and cannot take a box order.", nameof(orders));
            }

            var problem = BoxService.Check(entry.Car, order);
            if (problem != BoxOrderProblem.None)
            {
                throw new ArgumentException($"Box order for team {team} is invalid: {problem}.", nameof(orders));
            }
        }
    }

    private void RequireKnownTeams(IEnumerable<TeamId> teams)
    {
        foreach (var team in teams)
        {
            _ = Entry(team);
        }
    }

    private CarEntry RunRound(
        CarEntry entry,
        IReadOnlyDictionary<TeamId, BoxOrder> orders,
        IReadOnlyDictionary<TeamId, TeamIncident> incidents,
        TrackConditions conditions)
    {
        if (!entry.IsRunning)
        {
            return entry;
        }

        var order = orders.TryGetValue(entry.Id, out var requested) ? requested : BoxOrder.StayOut;
        var incident = incidents.TryGetValue(entry.Id, out var applied) ? applied : TeamIncident.None;

        var box = BoxService.Apply(entry.Car, order, _rules);
        var pitStops = entry.PitStops + (order.IsPitStop ? 1 : 0);
        var car = WithIncidentWear(box.Car, incident);

        if (incident.Retire is { } reason)
        {
            return Retired(entry, car, pitStops, reason);
        }

        if (!LapConsumption.HasFuelForLap(car, _rules))
        {
            return Retired(entry, car, pitStops, RetirementReason.OutOfFuel);
        }

        var lap = LapPace.LapSeconds(car, conditions, _rules) + box.TimeCostSeconds + incident.TimePenaltySeconds;

        return entry with
        {
            Car = LapConsumption.Apply(car, conditions, _rules),
            LapsCompleted = entry.LapsCompleted + 1,
            TotalTimeSeconds = entry.TotalTimeSeconds + lap,
            LastLapSeconds = lap,
            PitStops = pitStops,
        };
    }

    private static Car WithIncidentWear(Car car, TeamIncident incident)
    {
        var mounted = incident.ScrapMountedWheels ? car.Mounted.Scrapped() : car.Mounted;
        if (incident.ExtraWear > 0)
        {
            mounted = mounted.WithAddedWear(incident.ExtraWear);
        }

        return car with { Mounted = mounted };
    }

    private static CarEntry Retired(CarEntry entry, Car car, int pitStops, RetirementReason reason) =>
        entry with { Car = car, PitStops = pitStops, LastLapSeconds = 0, Retirement = reason };
}
