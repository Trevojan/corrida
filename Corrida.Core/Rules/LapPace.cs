using Corrida.Core.Domain;

namespace Corrida.Core.Rules;

public static class LapPace
{
    public static double LapSeconds(Car car, TrackConditions conditions, RulesTable rules)
    {
        ArgumentNullException.ThrowIfNull(car);
        ArgumentNullException.ThrowIfNull(rules);

        var mounted = car.Mounted;
        var effort = rules.EffortOf(car.Effort);
        var wheel = rules.Wheel(mounted.Type);
        var grip = rules.GripFactor(mounted.Type, conditions.Weather);

        return rules.BaseLapSeconds
            * grip
            * effort.TimeFactor
            * SpeedFactor(wheel, effort, rules)
            * DistanceFactor(wheel, mounted, rules)
            * WearFactor(mounted, rules)
            * WindFactor(conditions.Wind, rules);
    }

    private static double SpeedFactor(WheelProfile wheel, EffortProfile effort, RulesTable rules) =>
        wheel.SpeedWindowKmh.Contains(effort.NominalSpeedKmh) ? 1 : rules.WindowMissPaceFactor;

    private static double DistanceFactor(WheelProfile wheel, WheelSet mounted, RulesTable rules) =>
        wheel.DistanceWindowKm.Contains(mounted.DistanceKm) ? 1 : rules.WindowMissPaceFactor;

    private static double WearFactor(WheelSet mounted, RulesTable rules) =>
        mounted.IsScrapped
            ? rules.ScrappedPaceMultiplier
            : 1 + rules.WearPacePenalty * mounted.Wear;

    private static double WindFactor(Wind wind, RulesTable rules) =>
        wind.Direction switch
        {
            WindDirection.Headwind => 1 + rules.WindPaceFactor * wind.Force,
            WindDirection.Tailwind => 1 - rules.WindPaceFactor * wind.Force,
            WindDirection.Crosswind => 1,
            _ => throw new ArgumentOutOfRangeException(nameof(wind), wind.Direction, "Unknown wind direction."),
        };
}
