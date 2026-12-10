using System.Collections.ObjectModel;
using Corrida.Core.Domain;
using Corrida.Core.Race;
using Corrida.Core.Rules;

namespace Corrida.Core.Bots;

public static class BotStrategy
{
    public static BoxOrder Decide(RaceState state, TeamId team)
    {
        ArgumentNullException.ThrowIfNull(state);

        if (state.IsFinished)
        {
            throw new InvalidOperationException("The race is finished; no box order is given.");
        }

        var entry = state.Entry(team);
        if (!entry.IsRunning)
        {
            throw new InvalidOperationException($"Team {team} is retired and gives no box order.");
        }

        var rules = state.Rules;
        var car = entry.Car;
        var weather = state.Conditions.Weather;
        var lapsLeft = state.TotalLaps - state.LapsCompleted;
        var effort = ChooseEffort(lapsLeft, rules);
        var perLap = LapConsumption.FuelForLap(effort, rules);
        var fuelStop = NeedsFuelStop(car, perLap, lapsLeft, rules);
        var best = BestAvailableType(car, weather, rules);
        var swap = best is not null
            && CanSwap(car, lapsLeft)
            && WantsSwap(car, best.Value, fuelStop, weather, rules);

        return new BoxOrder(
            swap ? best : null,
            RefuelLiters(car, perLap, lapsLeft, fuelStop, swap, rules),
            effort != car.Effort ? effort : (Effort?)null);
    }

    public static IReadOnlyDictionary<TeamId, BoxOrder> DecideAll(RaceState state, IEnumerable<TeamId> bots)
    {
        ArgumentNullException.ThrowIfNull(state);
        ArgumentNullException.ThrowIfNull(bots);

        var orders = bots
            .Distinct()
            .Where(team => state.Entry(team).IsRunning)
            .ToDictionary(team => team, team => Decide(state, team));

        return new ReadOnlyDictionary<TeamId, BoxOrder>(orders);
    }

    private static Effort ChooseEffort(int lapsLeft, RulesTable rules) =>
        lapsLeft <= rules.BotPushFinalLaps ? Effort.Push : Effort.Normal;

    private static bool NeedsFuelStop(Car car, double perLap, int lapsLeft, RulesTable rules)
    {
        var fuel = car.Resources.FuelLiters;
        var withMargin = perLap * (1 + rules.BotFuelMarginLaps);
        var untilFinish = perLap * lapsLeft;

        return fuel < withMargin && fuel < untilFinish;
    }

    private static WheelType? BestAvailableType(Car car, Weather weather, RulesTable rules)
    {
        WheelType? best = null;
        foreach (var type in Enum.GetValues<WheelType>())
        {
            if (!car.Resources.Stock.Has(type))
            {
                continue;
            }

            if (best is null || IsBetterGrip(type, best.Value, weather, rules))
            {
                best = type;
            }
        }

        return best;
    }

    private static bool IsBetterGrip(WheelType candidate, WheelType incumbent, Weather weather, RulesTable rules)
    {
        var candidateGrip = rules.GripFactor(candidate, weather);
        var incumbentGrip = rules.GripFactor(incumbent, weather);
        if (candidateGrip < incumbentGrip)
        {
            return true;
        }

        if (candidateGrip > incumbentGrip)
        {
            return false;
        }

        return rules.Wheel(candidate).BaseWearPerLap < rules.Wheel(incumbent).BaseWearPerLap;
    }

    private static bool CanSwap(Car car, int lapsLeft) =>
        lapsLeft > 1 || car.Mounted.IsScrapped;

    private static bool WantsSwap(Car car, WheelType best, bool fuelStop, Weather weather, RulesTable rules)
    {
        var mounted = car.Mounted;
        if (mounted.Wear >= rules.BotWearSwapThreshold)
        {
            return true;
        }

        var gripGain = rules.GripFactor(mounted.Type, weather) - rules.GripFactor(best, weather);
        if (best != mounted.Type && gripGain >= rules.BotWeatherSwapGain)
        {
            return true;
        }

        return fuelStop && mounted.Wear >= rules.BotSwapWhenPittingWear;
    }

    private static double RefuelLiters(Car car, double perLap, int lapsLeft, bool fuelStop, bool swap, RulesTable rules)
    {
        var fuel = car.Resources.FuelLiters;
        var needsFuel = fuelStop || (swap && fuel < perLap * lapsLeft);
        if (!needsFuel)
        {
            return 0;
        }

        var room = rules.TankCapacityLiters - fuel;
        var wanted = perLap * (lapsLeft + rules.BotFuelMarginLaps) - fuel;

        return Math.Max(0, Math.Min(room, wanted));
    }
}
