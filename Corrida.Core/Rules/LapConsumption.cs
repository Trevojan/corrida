using Corrida.Core.Domain;

namespace Corrida.Core.Rules;

public static class LapConsumption
{
    /// <summary>Rounding left by burning a tank lap by lap; far below any amount of fuel a player can order.</summary>
    private const double FuelRoundingLiters = 1e-9;

    public static double FuelForLap(Effort effort, RulesTable rules)
    {
        ArgumentNullException.ThrowIfNull(rules);

        return rules.FuelPerLapLiters * rules.EffortOf(effort).FuelFactor;
    }

    public static double WearForLap(Car car, TrackConditions conditions, RulesTable rules)
    {
        ArgumentNullException.ThrowIfNull(car);
        ArgumentNullException.ThrowIfNull(rules);

        var type = car.Mounted.Type;
        var baseWear = rules.Wheel(type).BaseWearPerLap;
        var effortWear = rules.EffortOf(car.Effort).WearFactor;
        var suit = SuitMultiplier(type, conditions, rules);
        var cross = CrossMultiplier(conditions, rules);

        return baseWear * effortWear * suit * cross;
    }

    public static bool HasFuelForLap(Car car, RulesTable rules)
    {
        ArgumentNullException.ThrowIfNull(car);
        ArgumentNullException.ThrowIfNull(rules);

        return car.Resources.FuelLiters + FuelRoundingLiters >= FuelForLap(car.Effort, rules);
    }

    public static Car Apply(Car car, TrackConditions conditions, RulesTable rules)
    {
        ArgumentNullException.ThrowIfNull(car);
        ArgumentNullException.ThrowIfNull(rules);

        if (!HasFuelForLap(car, rules))
        {
            throw new InvalidOperationException("The car does not have the fuel for the next lap.");
        }

        var fuel = Math.Min(FuelForLap(car.Effort, rules), car.Resources.FuelLiters);
        var wear = WearForLap(car, conditions, rules);
        var mounted = car.Mounted
            .WithAddedWear(wear)
            .WithAddedDistance(rules.LapLengthKm);
        var resources = car.Resources.Burn(fuel);

        return car with { Mounted = mounted, Resources = resources };
    }

    private static double SuitMultiplier(WheelType type, TrackConditions conditions, RulesTable rules) =>
        type.IsSuitedFor(conditions.Weather) ? 1 : rules.OffWeatherWearMultiplier;

    private static double CrossMultiplier(TrackConditions conditions, RulesTable rules) =>
        conditions.Wind.Direction == WindDirection.Crosswind
            ? 1 + rules.CrosswindWearFactor * conditions.Wind.Force
            : 1;
}
