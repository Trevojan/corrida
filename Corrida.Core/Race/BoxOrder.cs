using Corrida.Core.Domain;
using Corrida.Core.Rules;

namespace Corrida.Core.Race;

public sealed record BoxOrder(WheelType? SwapTo = null, double RefuelLiters = 0, Effort? SetEffort = null)
{
    public static BoxOrder StayOut { get; } = new();

    public bool IsPitStop => SwapTo != null || RefuelLiters > 0;
}

public enum BoxOrderProblem { None, NoWheelSetInStock, NegativeRefuel }

public sealed record BoxResult(Car Car, double TimeCostSeconds, double LitersAdded);

public static class BoxService
{
    public static BoxOrderProblem Check(Car car, BoxOrder order)
    {
        ArgumentNullException.ThrowIfNull(car);
        ArgumentNullException.ThrowIfNull(order);

        if (!(order.RefuelLiters >= 0))
        {
            return BoxOrderProblem.NegativeRefuel;
        }

        if (order.SwapTo is { } type && !car.Resources.Stock.Has(type))
        {
            return BoxOrderProblem.NoWheelSetInStock;
        }

        return BoxOrderProblem.None;
    }

    public static BoxResult Apply(Car car, BoxOrder order, RulesTable rules)
    {
        ArgumentNullException.ThrowIfNull(rules);

        var problem = Check(car, order);
        if (problem != BoxOrderProblem.None)
        {
            throw new ArgumentException($"Box order cannot be applied: {problem}.", nameof(order));
        }

        var mounted = car.Mounted;
        var resources = car.Resources;
        if (order.SwapTo is { } type)
        {
            mounted = WheelSet.New(type);
            resources = resources.TakeWheelSet(type);
        }

        var room = rules.TankCapacityLiters - resources.FuelLiters;
        var litersAdded = Math.Max(0.0, Math.Min(order.RefuelLiters, room));
        resources = resources.WithFuel(resources.FuelLiters + litersAdded);

        var effort = order.SetEffort ?? car.Effort;
        var served = new Car(mounted, resources, effort);

        return new BoxResult(served, TimeCostSeconds(order, litersAdded, rules), litersAdded);
    }

    public static double TimeCostSeconds(BoxOrder order, double litersAdded, RulesTable rules)
    {
        ArgumentNullException.ThrowIfNull(order);
        ArgumentNullException.ThrowIfNull(rules);

        if (!(litersAdded >= 0))
        {
            throw new ArgumentOutOfRangeException(nameof(litersAdded), litersAdded, "Added fuel must not be negative.");
        }

        if (!order.IsPitStop)
        {
            return 0.0;
        }

        var wheelChange = order.SwapTo is null ? 0.0 : rules.WheelChangeSeconds;
        return rules.PitLaneLossSeconds + wheelChange + litersAdded / rules.RefuelLitersPerSecond;
    }
}
