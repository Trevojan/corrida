using Corrida.Core.Domain;
using Corrida.Core.Rules;

namespace Corrida.Core.Tests.Rules;

/// <summary>M01.S02.T02 — lap pace on the default rules, in seconds worked out by hand from CONTRACT.md.</summary>
public sealed class LapPaceDefaultsTests
{
    // 210 s x grip x effort x speed window. The set has run 20 km: inside every distance window, no wear, no wind.
    [Theory]
    [InlineData(WheelType.A, Weather.Dry, Effort.Conserve, 240.24)]
    [InlineData(WheelType.A, Weather.Dry, Effort.Normal, 231.0)]
    [InlineData(WheelType.A, Weather.Dry, Effort.Push, 233.0328)]
    [InlineData(WheelType.A, Weather.Rain, Effort.Conserve, 235.872)]
    [InlineData(WheelType.A, Weather.Rain, Effort.Normal, 226.8)]
    [InlineData(WheelType.A, Weather.Rain, Effort.Push, 228.79584)]
    [InlineData(WheelType.A, Weather.Snow, Effort.Conserve, 251.16)]
    [InlineData(WheelType.A, Weather.Snow, Effort.Normal, 241.5)]
    [InlineData(WheelType.A, Weather.Snow, Effort.Push, 243.6252)]
    [InlineData(WheelType.B, Weather.Dry, Effort.Conserve, 240.76416)]
    [InlineData(WheelType.B, Weather.Dry, Effort.Normal, 222.6)]
    [InlineData(WheelType.B, Weather.Dry, Effort.Push, 215.922)]
    [InlineData(WheelType.B, Weather.Rain, Effort.Conserve, 249.8496)]
    [InlineData(WheelType.B, Weather.Rain, Effort.Normal, 231.0)]
    [InlineData(WheelType.B, Weather.Rain, Effort.Push, 224.07)]
    [InlineData(WheelType.B, Weather.Snow, Effort.Conserve, 295.2768)]
    [InlineData(WheelType.B, Weather.Snow, Effort.Normal, 273.0)]
    [InlineData(WheelType.B, Weather.Snow, Effort.Push, 264.81)]
    [InlineData(WheelType.C, Weather.Dry, Effort.Conserve, 218.4)]
    [InlineData(WheelType.C, Weather.Dry, Effort.Normal, 210.0)]
    [InlineData(WheelType.C, Weather.Dry, Effort.Push, 203.7)]
    [InlineData(WheelType.C, Weather.Rain, Effort.Conserve, 257.712)]
    [InlineData(WheelType.C, Weather.Rain, Effort.Normal, 247.8)]
    [InlineData(WheelType.C, Weather.Rain, Effort.Push, 240.366)]
    [InlineData(WheelType.C, Weather.Snow, Effort.Conserve, 279.552)]
    [InlineData(WheelType.C, Weather.Snow, Effort.Normal, 268.8)]
    [InlineData(WheelType.C, Weather.Snow, Effort.Push, 260.736)]
    public void Every_wheel_weather_and_effort_has_its_lap_time(
        WheelType type, Weather weather, Effort effort, double expectedSeconds) =>
        LapPaceCase.AssertSeconds(
            expectedSeconds,
            LapPaceCase.Car(type, wear: 0, distanceKm: 20, effort),
            new TrackConditions(weather, Wind.Calm),
            RulesTable.Default);

    [Fact]
    public void Every_factor_multiplies_the_others() =>
        // 210 x 1.10 (B, Rain) x 1.04 (Conserve) x 1.04 (speed) x 1.04 (distance) x 1.05 (wear) x 1.025 (wind)
        LapPaceCase.AssertSeconds(
            279.65665728,
            LapPaceCase.Car(WheelType.B, wear: 0.5, distanceKm: 0, Effort.Conserve),
            new TrackConditions(Weather.Rain, new Wind(WindDirection.Headwind, 0.5)),
            RulesTable.Default);
}

/// <summary>M01.S02.T02 — each factor alone, on a table whose other factors are 1 (100 s lap).</summary>
public sealed class LapPaceFactorTests
{
    // Every number differs from its default, so a literal in LapPace cannot pass for the table's.
    private static readonly RulesTable Rules = new()
    {
        BaseLapSeconds = 100,
        WindowMissPaceFactor = 1.25,
        WearPacePenalty = 0.4,
        ScrappedPaceMultiplier = 3,
        WindPaceFactor = 0.2,
        Grip = new Dictionary<(WheelType Type, Weather Weather), double>
        {
            [(WheelType.B, Weather.Dry)] = 1,
            [(WheelType.B, Weather.Rain)] = 2,
        },
        Wheels = new Dictionary<WheelType, WheelProfile>
        {
            [WheelType.B] = new(BaseWearPerLap: 0.9, new Window(100, 200), new Window(10, 50)),
        },
        Efforts = new Dictionary<Effort, EffortProfile>
        {
            [Effort.Conserve] = Profile(speedKmh: 99.9),
            [Effort.Normal] = Profile(speedKmh: 150),
            [Effort.Push] = Profile(speedKmh: 200.1),
        },
    };

    [Fact]
    public void The_neutral_lap_is_the_base_lap() => AssertSeconds(100);

    [Fact]
    public void Grip_is_read_for_the_mounted_type_and_the_lap_weather() =>
        AssertSeconds(200, weather: Weather.Rain);

    [Fact]
    public void Effort_scales_by_its_time_factor_only() =>
        LapPaceCase.AssertSeconds(
            70,
            LapPaceCase.Car(WheelType.B, wear: 0, distanceKm: 20, Effort.Normal),
            TrackConditions.DryCalm,
            Rules with
            {
                Efforts = new Dictionary<Effort, EffortProfile>
                {
                    [Effort.Normal] = new(TimeFactor: 0.7, WearFactor: 5, FuelFactor: 7, NominalSpeedKmh: 150),
                },
            });

    [Theory]
    [InlineData(Effort.Conserve, 125)]
    [InlineData(Effort.Normal, 100)]
    [InlineData(Effort.Push, 125)]
    public void A_nominal_speed_outside_the_window_costs_one_miss(Effort effort, double expectedSeconds) =>
        AssertSeconds(expectedSeconds, effort: effort);

    [Theory]
    [InlineData(100)]
    [InlineData(200)]
    public void A_nominal_speed_on_the_edge_of_the_window_costs_nothing(double speedKmh) =>
        LapPaceCase.AssertSeconds(
            100,
            LapPaceCase.Car(WheelType.B, wear: 0, distanceKm: 20, Effort.Normal),
            TrackConditions.DryCalm,
            Rules with
            {
                Efforts = new Dictionary<Effort, EffortProfile> { [Effort.Normal] = Profile(speedKmh) },
            });

    [Theory]
    [InlineData(0, 125)]
    [InlineData(9.99, 125)]
    [InlineData(10, 100)]
    [InlineData(50, 100)]
    [InlineData(50.01, 125)]
    public void A_set_distance_outside_the_window_costs_one_miss(double distanceKm, double expectedSeconds) =>
        AssertSeconds(expectedSeconds, distanceKm: distanceKm);

    [Fact]
    public void Two_misses_cost_twice() =>
        AssertSeconds(156.25, distanceKm: 0, effort: Effort.Push);

    [Theory]
    [InlineData(0.25, 110)]
    [InlineData(0.5, 120)]
    [InlineData(0.999, 139.96)]
    public void Wear_slows_the_lap_in_proportion(double wear, double expectedSeconds) =>
        AssertSeconds(expectedSeconds, wear: wear);

    [Fact]
    public void A_scrapped_set_pays_the_scrapped_multiplier_in_place_of_the_wear_penalty() =>
        AssertSeconds(300, wear: 1);

    [Theory]
    [InlineData(WindDirection.Headwind, 0, 100)]
    [InlineData(WindDirection.Headwind, 0.5, 110)]
    [InlineData(WindDirection.Headwind, 1, 120)]
    [InlineData(WindDirection.Tailwind, 0, 100)]
    [InlineData(WindDirection.Tailwind, 0.5, 90)]
    [InlineData(WindDirection.Tailwind, 1, 80)]
    [InlineData(WindDirection.Crosswind, 0.5, 100)]
    [InlineData(WindDirection.Crosswind, 1, 100)]
    public void Wind_slows_ahead_helps_behind_and_leaves_pace_alone_across(
        WindDirection direction, double force, double expectedSeconds) =>
        AssertSeconds(expectedSeconds, wind: new Wind(direction, force));

    [Fact]
    public void Fuel_and_spare_sets_do_not_change_the_pace()
    {
        var car = LapPaceCase.Car(WheelType.B, wear: 0, distanceKm: 20, Effort.Normal);
        var loaded = car with
        {
            Resources = new CarResources(90, WheelStock.Of(new Dictionary<WheelType, int> { [WheelType.B] = 2 })),
        };

        LapPaceCase.AssertSeconds(100, loaded, TrackConditions.DryCalm, Rules);
    }

    private static EffortProfile Profile(double speedKmh) =>
        new(TimeFactor: 1, WearFactor: 5, FuelFactor: 7, NominalSpeedKmh: speedKmh);

    private static void AssertSeconds(
        double expectedSeconds,
        double wear = 0,
        double distanceKm = 20,
        Effort effort = Effort.Normal,
        Weather weather = Weather.Dry,
        Wind wind = default) =>
        LapPaceCase.AssertSeconds(
            expectedSeconds,
            LapPaceCase.Car(WheelType.B, wear, distanceKm, effort),
            new TrackConditions(weather, wind),
            Rules);
}

/// <summary>M01.S02.T02 — refusals (CONTRACT.md, Conventions: Errors; M01.S02.T01: missing keys).</summary>
public sealed class LapPaceRefusalTests
{
    private static readonly Car AnyCar = LapPaceCase.Car(WheelType.C, wear: 0, distanceKm: 0, Effort.Normal);

    [Fact]
    public void A_null_car_is_refused() =>
        Assert.Throws<ArgumentNullException>(
            "car", () => LapPace.LapSeconds(null!, TrackConditions.DryCalm, RulesTable.Default));

    [Fact]
    public void A_null_rules_table_is_refused() =>
        Assert.Throws<ArgumentNullException>(
            "rules", () => LapPace.LapSeconds(AnyCar, TrackConditions.DryCalm, null!));

    [Fact]
    public void An_undefined_wind_direction_is_refused() =>
        Assert.Throws<ArgumentOutOfRangeException>(
            () => LapPace.LapSeconds(
                AnyCar,
                new TrackConditions(Weather.Dry, new Wind((WindDirection)99, 0.5)),
                RulesTable.Default));

    [Fact]
    public void An_effort_wheel_or_weather_the_table_lacks_is_refused()
    {
        AssertMissing(AnyCar with { Effort = (Effort)99 }, Weather.Dry);
        AssertMissing(AnyCar with { Mounted = WheelSet.New((WheelType)99) }, Weather.Dry);
        AssertMissing(AnyCar, (Weather)99);
    }

    private static void AssertMissing(Car car, Weather weather) =>
        Assert.Throws<KeyNotFoundException>(
            () => LapPace.LapSeconds(car, new TrackConditions(weather, Wind.Calm), RulesTable.Default));
}

/// <summary>The car and the comparison every lap pace test shares.</summary>
internal static class LapPaceCase
{
    private const double ToleranceSeconds = 1e-7;

    public static Car Car(WheelType type, double wear, double distanceKm, Effort effort) =>
        new(new WheelSet(type, wear, distanceKm), new CarResources(30, WheelStock.Empty), effort);

    public static void AssertSeconds(double expected, Car car, TrackConditions conditions, RulesTable rules) =>
        Assert.Equal(expected, LapPace.LapSeconds(car, conditions, rules), ToleranceSeconds);
}
