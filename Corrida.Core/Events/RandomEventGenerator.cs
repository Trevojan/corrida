using Corrida.Core.Domain;
using Corrida.Core.Race;
using Corrida.Core.Rules;

namespace Corrida.Core.Events;

public static class RandomEventGenerator
{
    public static IReadOnlyList<RaceEvent> Generate(RulesTable rules, IRandomSource random)
    {
        ArgumentNullException.ThrowIfNull(rules);
        ArgumentNullException.ThrowIfNull(random);

        var events = new List<RaceEvent>();
        for (var lap = 1; lap <= rules.TotalLaps; lap++)
        {
            if (GenerateForLap(rules, random, lap) is { } generated)
            {
                events.Add(generated);
            }
        }

        return events;
    }

    private static RaceEvent? GenerateForLap(RulesTable rules, IRandomSource random, int lap)
    {
        if (random.NextDouble() >= rules.EventChancePerLap)
        {
            return null;
        }

        if (DrawKind(rules, random) is not { } kind)
        {
            return null;
        }

        var from = new LapCell(lap, random.NextInt(0, rules.CellsPerLap));
        var intensity = rules.EventMinIntensity + (random.NextDouble() * (1 - rules.EventMinIntensity));

        if (kind is EventKind.Wind or EventKind.Rain or EventKind.Snow)
        {
            return WeatherEvent(rules, random, kind, from, intensity);
        }

        return new RaceEvent(kind, new CellRange(from, from), null, intensity);
    }

    private static RaceEvent WeatherEvent(RulesTable rules, IRandomSource random, EventKind kind, LapCell from, double intensity)
    {
        var span = random.NextInt(1, rules.MaxWeatherSpanLaps + 1);
        var lastLap = Math.Min(from.Lap + span - 1, rules.TotalLaps);
        var to = new LapCell(lastLap, rules.CellsPerLap - 1);
        var direction = kind == EventKind.Wind
            ? (WindDirection)random.NextInt(0, Enum.GetValues<WindDirection>().Length)
            : WindDirection.Headwind;

        return new RaceEvent(kind, new CellRange(from, to), null, intensity, direction);
    }

    private static EventKind? DrawKind(RulesTable rules, IRandomSource random)
    {
        var weights = Enum.GetValues<EventKind>()
            .Select(kind => (Kind: kind, Weight: WeightOf(rules, kind)))
            .ToArray();
        var total = weights.Sum(entry => entry.Weight);
        if (total <= 0)
        {
            return null;
        }

        var threshold = random.NextDouble() * total;
        var cumulative = 0.0;
        foreach (var entry in weights)
        {
            cumulative += entry.Weight;
            if (cumulative > threshold)
            {
                return entry.Kind;
            }
        }

        return weights.Last(entry => entry.Weight > 0).Kind;
    }

    private static double WeightOf(RulesTable rules, EventKind kind) => kind switch
    {
        EventKind.Accident => rules.WeightAccident,
        EventKind.Wind => rules.WeightWind,
        EventKind.Rain => rules.WeightRain,
        EventKind.Snow => rules.WeightSnow,
        EventKind.Collision => rules.WeightCollision,
        EventKind.WheelLoss => rules.WeightWheelLoss,
        EventKind.EngineFailure => rules.WeightEngineFailure,
        _ => throw new ArgumentOutOfRangeException(nameof(kind), kind, "Unknown event kind."),
    };
}
