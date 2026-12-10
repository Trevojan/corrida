using Corrida.Core.Domain;
using Corrida.Core.Race;
using Corrida.Core.Rules;

namespace Corrida.Core.Events;

public enum EventKind { Accident, Wind, Rain, Snow, Collision, WheelLoss, EngineFailure }

public readonly record struct LapCell : IComparable<LapCell>
{
    public LapCell(int lap, int cell)
    {
        if (lap < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(lap), lap, "Laps are 1-based.");
        }

        if (cell < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(cell), cell, "Cells are 0-based.");
        }

        Lap = lap;
        Cell = cell;
    }

    public int Lap { get; }

    public int Cell { get; }

    public int CompareTo(LapCell other)
    {
        var byLap = Lap.CompareTo(other.Lap);
        return byLap != 0 ? byLap : Cell.CompareTo(other.Cell);
    }

    public static bool operator <(LapCell left, LapCell right) => left.CompareTo(right) < 0;

    public static bool operator <=(LapCell left, LapCell right) => left.CompareTo(right) <= 0;

    public static bool operator >(LapCell left, LapCell right) => left.CompareTo(right) > 0;

    public static bool operator >=(LapCell left, LapCell right) => left.CompareTo(right) >= 0;
}

public readonly record struct CellRange
{
    public CellRange(LapCell from, LapCell to)
    {
        if (from > to)
        {
            throw new ArgumentException("A range cannot end before it starts.", nameof(to));
        }

        From = from;
        To = to;
    }

    public LapCell From { get; }

    public LapCell To { get; }

    public bool Contains(LapCell cell) => From <= cell && cell <= To;

    public int CellsCoveredOn(int lap, int cellsPerLap)
    {
        if (lap < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(lap), lap, "Laps are 1-based.");
        }

        if (cellsPerLap < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(cellsPerLap), cellsPerLap, "A lap has at least one cell.");
        }

        var covered = 0;
        for (var cell = 0; cell < cellsPerLap; cell++)
        {
            if (Contains(new LapCell(lap, cell)))
            {
                covered++;
            }
        }

        return covered;
    }
}

public sealed record RaceEvent
{
    public RaceEvent(EventKind kind, CellRange range, TeamId? target = null, double intensity = 1.0, WindDirection windDirection = WindDirection.Headwind)
    {
        if (!(intensity >= 0 && intensity <= 1))
        {
            throw new ArgumentOutOfRangeException(nameof(intensity), intensity, "Intensity must be within [0, 1].");
        }

        if (target.HasValue && IsWeather(kind))
        {
            throw new ArgumentException("Weather and wind events cannot target a team.", nameof(target));
        }

        Kind = kind;
        Range = range;
        Target = target;
        Intensity = intensity;
        WindDirection = kind == EventKind.Wind ? windDirection : WindDirection.Headwind;
    }

    public EventKind Kind { get; }

    public CellRange Range { get; }

    public TeamId? Target { get; }

    public double Intensity { get; }

    public WindDirection WindDirection { get; }

    public bool IsOneShot => Kind is EventKind.Accident or EventKind.Collision or EventKind.WheelLoss or EventKind.EngineFailure;

    private static bool IsWeather(EventKind kind) => kind is EventKind.Wind or EventKind.Rain or EventKind.Snow;
}

public static class EventEffects
{
    public static RoundModifiers ForNextLap(RaceState state, IReadOnlyList<RaceEvent> events, IRandomSource random)
    {
        ArgumentNullException.ThrowIfNull(state);
        ArgumentNullException.ThrowIfNull(events);
        ArgumentNullException.ThrowIfNull(random);

        if (state.IsFinished)
        {
            throw new InvalidOperationException("The race is finished; no further lap can run.");
        }

        var lap = state.LapsCompleted + 1;
        return new RoundModifiers(
            ConditionsFor(state, events, lap),
            IncidentsFor(state, events, lap, random));
    }

    private static TrackConditions? ConditionsFor(RaceState state, IReadOnlyList<RaceEvent> events, int lap)
    {
        var cellsPerLap = state.Rules.CellsPerLap;
        var anyWeatherCovered = events.Any(raceEvent =>
            raceEvent.Kind is EventKind.Wind or EventKind.Rain or EventKind.Snow
            && CoverageOf(raceEvent, lap, cellsPerLap) > 0);

        if (!anyWeatherCovered)
        {
            return null;
        }

        return new TrackConditions(WeatherFor(state, events, lap), WindFor(state, events, lap));
    }

    private static Weather WeatherFor(RaceState state, IReadOnlyList<RaceEvent> events, int lap)
    {
        var threshold = state.Rules.WeatherCoverageThreshold;
        var cellsPerLap = state.Rules.CellsPerLap;

        if (CoversAtLeast(events, EventKind.Snow, lap, cellsPerLap, threshold))
        {
            return Weather.Snow;
        }

        if (CoversAtLeast(events, EventKind.Rain, lap, cellsPerLap, threshold))
        {
            return Weather.Rain;
        }

        return state.BaseConditions.Weather;
    }

    private static Wind WindFor(RaceState state, IReadOnlyList<RaceEvent> events, int lap)
    {
        var cellsPerLap = state.Rules.CellsPerLap;
        var strongest = events
            .Where(raceEvent => raceEvent.Kind == EventKind.Wind && CoverageOf(raceEvent, lap, cellsPerLap) > 0)
            .OrderByDescending(raceEvent => raceEvent.Intensity * CoverageOf(raceEvent, lap, cellsPerLap))
            .FirstOrDefault();

        if (strongest is null)
        {
            return state.BaseConditions.Wind;
        }

        return new Wind(strongest.WindDirection, strongest.Intensity * CoverageOf(strongest, lap, cellsPerLap));
    }

    private static Dictionary<TeamId, TeamIncident> IncidentsFor(RaceState state, IReadOnlyList<RaceEvent> events, int lap, IRandomSource random)
    {
        var incidents = new Dictionary<TeamId, TeamIncident>();
        var running = state.Entries.Where(entry => entry.IsRunning).ToList();

        foreach (var raceEvent in events.Where(raceEvent => raceEvent.IsOneShot && raceEvent.Range.From.Lap == lap))
        {
            var victim = VictimOf(raceEvent, running, random);
            if (victim is null)
            {
                continue;
            }

            foreach (var (team, incident) in EffectOn(raceEvent, victim.Value, state))
            {
                Merge(incidents, team, incident);
            }
        }

        return incidents;
    }

    private static TeamId? VictimOf(RaceEvent raceEvent, IReadOnlyList<CarEntry> running, IRandomSource random)
    {
        if (raceEvent.Target is { } target)
        {
            return running.Any(entry => entry.Id == target) ? target : null;
        }

        if (running.Count == 0)
        {
            return null;
        }

        return running[random.NextInt(0, running.Count)].Id;
    }

    private static (TeamId Team, TeamIncident Incident)[] EffectOn(RaceEvent raceEvent, TeamId victim, RaceState state)
    {
        var rules = state.Rules;
        return raceEvent.Kind switch
        {
            EventKind.Accident => [(victim, new TeamIncident(Retire: RetirementReason.Accident))],
            EventKind.Collision => CollisionEffects(raceEvent, victim, state),
            EventKind.WheelLoss => [(victim, new TeamIncident(
                TimePenaltySeconds: rules.WheelLossTimePenaltySeconds * raceEvent.Intensity,
                ScrapMountedWheels: true))],
            EventKind.EngineFailure => [(victim, new TeamIncident(
                TimePenaltySeconds: rules.EngineFailureTimePenaltySeconds * raceEvent.Intensity))],
            _ => [],
        };
    }

    private static (TeamId Team, TeamIncident Incident)[] CollisionEffects(RaceEvent raceEvent, TeamId victim, RaceState state)
    {
        var partner = PartnerOf(victim, state);
        if (partner is null)
        {
            return [];
        }

        var incident = new TeamIncident(
            TimePenaltySeconds: state.Rules.CollisionTimePenaltySeconds * raceEvent.Intensity,
            ExtraWear: state.Rules.CollisionExtraWear * raceEvent.Intensity);

        return [(victim, incident), (partner.Value, incident)];
    }

    private static TeamId? PartnerOf(TeamId victim, RaceState state)
    {
        var standings = Standings.Of(state);
        var position = standings.Single(standing => standing.Team == victim).Position;
        var partnerPosition = position > 1 ? position - 1 : position + 1;

        if (partnerPosition > standings.Count)
        {
            return null;
        }

        var partner = standings[partnerPosition - 1];
        return partner.Retirement is null ? partner.Team : null;
    }

    private static void Merge(Dictionary<TeamId, TeamIncident> incidents, TeamId team, TeamIncident incident)
    {
        incidents[team] = incidents.TryGetValue(team, out var existing)
            ? existing.Combine(incident)
            : incident;
    }

    private static bool CoversAtLeast(IReadOnlyList<RaceEvent> events, EventKind kind, int lap, int cellsPerLap, double threshold) =>
        events.Any(raceEvent => raceEvent.Kind == kind && CoverageOf(raceEvent, lap, cellsPerLap) >= threshold);

    private static double CoverageOf(RaceEvent raceEvent, int lap, int cellsPerLap) =>
        raceEvent.Range.CellsCoveredOn(lap, cellsPerLap) / (double)cellsPerLap;
}
