using Corrida.Core.Domain;
using Corrida.Core.Rules;

namespace Corrida.Core.Tests.Rules;

/// <summary>M01.S02.T03 — wear and fuel on the default rules, worked out by hand from CONTRACT.md.</summary>
public sealed class LapConsumptionDefaultsTests
{
    [Theory]
    [InlineData(Effort.Conserve, 6.8)]
    [InlineData(Effort.Normal, 8.0)]
    [InlineData(Effort.Push, 9.2)]
    public void Every_effort_has_its_fuel_per_lap(Effort effort, double expectedLiters) =>
        LapConsumptionCase.AssertClose(expectedLiters, LapConsumption.FuelForLap(effort, RulesTable.Default));

    // Base wear x effort x 1.5 outside the type's weather, with no wind.
    [Theory]
    [InlineData(WheelType.A, Weather.Dry, Effort.Conserve, 0.0735)]
    [InlineData(WheelType.A, Weather.Dry, Effort.Normal, 0.105)]
    [InlineData(WheelType.A, Weather.Dry, Effort.Push, 0.1575)]
    [InlineData(WheelType.A, Weather.Rain, Effort.Conserve, 0.049)]
    [InlineData(WheelType.A, Weather.Rain, Effort.Normal, 0.07)]
    [InlineData(WheelType.A, Weather.Rain, Effort.Push, 0.105)]
    [InlineData(WheelType.A, Weather.Snow, Effort.Conserve, 0.049)]
    [InlineData(WheelType.A, Weather.Snow, Effort.Normal, 0.07)]
    [InlineData(WheelType.A, Weather.Snow, Effort.Push, 0.105)]
    [InlineData(WheelType.B, Weather.Dry, Effort.Conserve, 0.05775)]
    [InlineData(WheelType.B, Weather.Dry, Effort.Normal, 0.0825)]
    [InlineData(WheelType.B, Weather.Dry, Effort.Push, 0.12375)]
    [InlineData(WheelType.B, Weather.Rain, Effort.Conserve, 0.0385)]
    [InlineData(WheelType.B, Weather.Rain, Effort.Normal, 0.055)]
    [InlineData(WheelType.B, Weather.Rain, Effort.Push, 0.0825)]
    [InlineData(WheelType.B, Weather.Snow, Effort.Conserve, 0.05775)]
    [InlineData(WheelType.B, Weather.Snow, Effort.Normal, 0.0825)]
    [InlineData(WheelType.B, Weather.Snow, Effort.Push, 0.12375)]
    [InlineData(WheelType.C, Weather.Dry, Effort.Conserve, 0.028)]
    [InlineData(WheelType.C, Weather.Dry, Effort.Normal, 0.04)]
    [InlineData(WheelType.C, Weather.Dry, Effort.Push, 0.06)]
    [InlineData(WheelType.C, Weather.Rain, Effort.Conserve, 0.028)]
    [InlineData(WheelType.C, Weather.Rain, Effort.Normal, 0.04)]
    [InlineData(WheelType.C, Weather.Rain, Effort.Push, 0.06)]
    [InlineData(WheelType.C, Weather.Snow, Effort.Conserve, 0.028)]
    [InlineData(WheelType.C, Weather.Snow, Effort.Normal, 0.04)]
    [InlineData(WheelType.C, Weather.Snow, Effort.Push, 0.06)]
    public void Every_wheel_weather_and_effort_has_its_wear_per_lap(
        WheelType type, Weather weather, Effort effort, double expectedWear) =>
        LapConsumptionCase.AssertClose(
            expectedWear,
            LapConsumption.WearForLap(
                LapConsumptionCase.Car(type, effort),
                new TrackConditions(weather, Wind.Calm),
                RulesTable.Default));

    // Burning 6.8 L or 9.2 L lap by lap leaves a rounding error, which must not cost the last lap.
    [Theory]
    [InlineData(Effort.Conserve, 13)]
    [InlineData(Effort.Normal, 11)]
    [InlineData(Effort.Push, 9)]
    public void Fuel_for_an_exact_number_of_laps_runs_exactly_that_many(Effort effort, int mostLapsInATank)
    {
        for (var laps = 1; laps <= mostLapsInATank; laps++)
        {
            var fuel = laps * LapConsumption.FuelForLap(effort, RulesTable.Default);
            var car = LapConsumptionCase.Car(WheelType.C, effort, fuel);

            for (var lap = 1; lap <= laps; lap++)
            {
                car = LapConsumption.Apply(car, TrackConditions.DryCalm, RulesTable.Default);
            }

            LapConsumptionCase.AssertClose(0, car.Resources.FuelLiters);
            Assert.False(LapConsumption.HasFuelForLap(car, RulesTable.Default));
        }
    }

    [Fact]
    public void One_lap_moves_fuel_wear_and_distance_together()
    {
        // B in Snow on Push under a half crosswind: 0.055 x 1.5 x 1.5 x 1.25 wear, 9.2 L, 13.626 km.
        var after = LapConsumption.Apply(
            LapConsumptionCase.Car(WheelType.B, Effort.Push, fuelLiters: 50, wear: 0.2, distanceKm: 30),
            new TrackConditions(Weather.Snow, new Wind(WindDirection.Crosswind, 0.5)),
            RulesTable.Default);

        LapConsumptionCase.AssertClose(40.8, after.Resources.FuelLiters);
        LapConsumptionCase.AssertClose(0.3546875, after.Mounted.Wear);
        LapConsumptionCase.AssertClose(43.626, after.Mounted.DistanceKm);
    }
}

/// <summary>M01.S02.T03 — each factor alone, on a table where no number is its default.</summary>
public sealed class LapConsumptionFactorTests
{
    private static readonly RulesTable Rules = new()
    {
        FuelPerLapLiters = 10,
        LapLengthKm = 7,
        OffWeatherWearMultiplier = 3,
        CrosswindWearFactor = 0.8,
        Wheels = new Dictionary<WheelType, WheelProfile>
        {
            [WheelType.B] = new(BaseWearPerLap: 0.1, new Window(0, 1), new Window(0, 1)),
        },
        Efforts = new Dictionary<Effort, EffortProfile>
        {
            [Effort.Normal] = new(TimeFactor: 11, WearFactor: 1, FuelFactor: 1, NominalSpeedKmh: 13),
            [Effort.Push] = new(TimeFactor: 11, WearFactor: 2, FuelFactor: 1.25, NominalSpeedKmh: 13),
        },
    };

    [Theory]
    [InlineData(Effort.Normal, 10)]
    [InlineData(Effort.Push, 12.5)]
    public void Fuel_scales_by_the_fuel_factor_only(Effort effort, double expectedLiters) =>
        LapConsumptionCase.AssertClose(expectedLiters, LapConsumption.FuelForLap(effort, Rules));

    [Theory]
    [InlineData(Effort.Normal, 0.1)]
    [InlineData(Effort.Push, 0.2)]
    public void Wear_scales_by_the_wear_factor_only(Effort effort, double expectedWear) =>
        AssertWear(expectedWear, effort: effort);

    [Fact]
    public void Weather_the_type_is_not_suited_for_multiplies_wear() => AssertWear(0.3, weather: Weather.Dry);

    [Theory]
    [InlineData(WindDirection.Crosswind, 0, 0.1)]
    [InlineData(WindDirection.Crosswind, 0.5, 0.14)]
    [InlineData(WindDirection.Crosswind, 1, 0.18)]
    [InlineData(WindDirection.Headwind, 1, 0.1)]
    [InlineData(WindDirection.Tailwind, 1, 0.1)]
    public void Only_a_crosswind_adds_wear(WindDirection direction, double force, double expectedWear) =>
        AssertWear(expectedWear, wind: new Wind(direction, force));

    [Fact]
    public void Every_wear_factor_multiplies_the_others() =>
        AssertWear(0.84, Effort.Push, Weather.Dry, new Wind(WindDirection.Crosswind, 0.5));

    [Fact]
    public void Wear_and_distance_already_on_the_set_do_not_change_the_wear_of_a_lap() =>
        LapConsumptionCase.AssertClose(
            0.1,
            LapConsumption.WearForLap(
                LapConsumptionCase.Car(WheelType.B, Effort.Normal, wear: 0.9, distanceKm: 500),
                new TrackConditions(Weather.Rain, Wind.Calm),
                Rules));

    [Theory]
    [InlineData(Effort.Normal, 0, false)]
    [InlineData(Effort.Normal, 9.99, false)]
    [InlineData(Effort.Normal, 9.99999999, false)]
    [InlineData(Effort.Normal, 9.9999999999, true)]
    [InlineData(Effort.Normal, 10, true)]
    [InlineData(Effort.Normal, 11, true)]
    [InlineData(Effort.Push, 11, false)]
    [InlineData(Effort.Push, 12.5, true)]
    public void A_car_has_fuel_from_exactly_one_lap_at_its_effort(Effort effort, double fuelLiters, bool expected) =>
        Assert.Equal(
            expected, LapConsumption.HasFuelForLap(LapConsumptionCase.Car(WheelType.B, effort, fuelLiters), Rules));

    [Fact]
    public void A_lap_on_the_last_drop_empties_the_tank() =>
        Assert.Equal(0, Lap(LapConsumptionCase.Car(WheelType.B, Effort.Push, fuelLiters: 12.5)).Resources.FuelLiters);

    [Fact]
    public void A_lap_adds_the_lap_length_and_its_wear_to_the_mounted_set()
    {
        var after = Lap(LapConsumptionCase.Car(WheelType.B, Effort.Normal, wear: 0.25, distanceKm: 3));

        LapConsumptionCase.AssertClose(0.35, after.Mounted.Wear);
        LapConsumptionCase.AssertClose(10, after.Mounted.DistanceKm);
    }

    [Theory]
    [InlineData(0.95)]
    [InlineData(1)]
    public void Wear_stops_at_one_and_a_scrapped_set_still_runs(double wear)
    {
        var after = Lap(LapConsumptionCase.Car(WheelType.B, Effort.Normal, wear: wear));

        Assert.Equal(1, after.Mounted.Wear);
        Assert.True(after.Mounted.IsScrapped);
        LapConsumptionCase.AssertClose(7, after.Mounted.DistanceKm);
    }

    [Fact]
    public void A_lap_keeps_effort_type_and_stock_and_leaves_the_given_car_as_it_was()
    {
        var stock = WheelStock.Of(new Dictionary<WheelType, int> { [WheelType.A] = 2, [WheelType.C] = 1 });
        var before = new Car(new WheelSet(WheelType.B, 0.25, 3), new CarResources(50, stock), Effort.Push);

        var after = Lap(before);

        Assert.Equal(Effort.Push, after.Effort);
        Assert.Equal(WheelType.B, after.Mounted.Type);
        Assert.Equal(stock, after.Resources.Stock);
        Assert.Equal(new Car(new WheelSet(WheelType.B, 0.25, 3), new CarResources(50, stock), Effort.Push), before);
    }

    private static Car Lap(Car car) =>
        LapConsumption.Apply(car, new TrackConditions(Weather.Rain, Wind.Calm), Rules);

    private static void AssertWear(
        double expectedWear, Effort effort = Effort.Normal, Weather weather = Weather.Rain, Wind wind = default) =>
        LapConsumptionCase.AssertClose(
            expectedWear,
            LapConsumption.WearForLap(
                LapConsumptionCase.Car(WheelType.B, effort), new TrackConditions(weather, wind), Rules));
}

/// <summary>M01.S02.T03 — refusals (CONTRACT.md, Conventions: Errors; M01.S02.T01: missing keys).</summary>
public sealed class LapConsumptionRefusalTests
{
    private static readonly Car AnyCar = LapConsumptionCase.Car(WheelType.C, Effort.Normal);

    [Fact]
    public void A_null_car_is_refused()
    {
        Assert.Throws<ArgumentNullException>(
            "car", () => LapConsumption.WearForLap(null!, TrackConditions.DryCalm, RulesTable.Default));
        Assert.Throws<ArgumentNullException>("car", () => LapConsumption.HasFuelForLap(null!, RulesTable.Default));
        Assert.Throws<ArgumentNullException>(
            "car", () => LapConsumption.Apply(null!, TrackConditions.DryCalm, RulesTable.Default));
    }

    [Fact]
    public void A_null_rules_table_is_refused()
    {
        Assert.Throws<ArgumentNullException>("rules", () => LapConsumption.FuelForLap(Effort.Normal, null!));
        Assert.Throws<ArgumentNullException>(
            "rules", () => LapConsumption.WearForLap(AnyCar, TrackConditions.DryCalm, null!));
        Assert.Throws<ArgumentNullException>("rules", () => LapConsumption.HasFuelForLap(AnyCar, null!));
        Assert.Throws<ArgumentNullException>(
            "rules", () => LapConsumption.Apply(AnyCar, TrackConditions.DryCalm, null!));
    }

    [Fact]
    public void A_lap_without_the_fuel_for_it_is_refused() =>
        Assert.Throws<InvalidOperationException>(
            () => LapConsumption.Apply(
                LapConsumptionCase.Car(WheelType.C, Effort.Normal, fuelLiters: 7.99),
                TrackConditions.DryCalm,
                RulesTable.Default));

    [Fact]
    public void An_effort_or_wheel_the_table_lacks_is_refused()
    {
        var unknownEffort = AnyCar with { Effort = (Effort)99 };
        var unknownWheel = AnyCar with { Mounted = WheelSet.New((WheelType)99) };

        Assert.Throws<KeyNotFoundException>(
            () => LapConsumption.FuelForLap(unknownEffort.Effort, RulesTable.Default));
        Assert.Throws<KeyNotFoundException>(
            () => LapConsumption.WearForLap(unknownEffort, TrackConditions.DryCalm, RulesTable.Default));
        Assert.Throws<KeyNotFoundException>(
            () => LapConsumption.WearForLap(unknownWheel, TrackConditions.DryCalm, RulesTable.Default));
    }
}

/// <summary>The car and the comparison every lap consumption test shares.</summary>
internal static class LapConsumptionCase
{
    private const double Tolerance = 1e-9;

    public static Car Car(
        WheelType type, Effort effort, double fuelLiters = 90, double wear = 0, double distanceKm = 0) =>
        new(new WheelSet(type, wear, distanceKm), new CarResources(fuelLiters, WheelStock.Empty), effort);

    public static void AssertClose(double expected, double actual) => Assert.Equal(expected, actual, Tolerance);
}
