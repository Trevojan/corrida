using System.Reflection;
using Corrida.Core.Domain;
using Corrida.Core.Rules;

namespace Corrida.Core.Tests.Rules;

/// <summary>M01.S02.T01 — window (CONTRACT.md, Signatures: M01.S02.T01).</summary>
public sealed class WindowTests
{
    [Theory]
    [InlineData(219.999, false)]
    [InlineData(220, true)]
    [InlineData(240, true)]
    [InlineData(260, true)]
    [InlineData(260.001, false)]
    public void Contains_is_inclusive_at_both_ends(double value, bool expected) =>
        Assert.Equal(expected, new Window(220, 260).Contains(value));
}

/// <summary>M01.S02.T01 — every default of CONTRACT.md, "Rules table defaults".</summary>
public sealed class RulesTableDefaultsTests
{
    public static TheoryData<string, object> ScalarDefaults => new()
    {
        { "TotalLaps", 24 },
        { "LapLengthKm", 13.626 },
        { "BaseLapSeconds", 210.0 },
        { "GridGapSeconds", 0.5 },
        { "CellsPerLap", 4 },
        { "TankCapacityLiters", 90.0 },
        { "StartingFuelLiters", 90.0 },
        { "StartingWheelType", WheelType.C },
        { "StartingEffort", Effort.Normal },
        { "OffWeatherWearMultiplier", 1.5 },
        { "WindowMissPaceFactor", 1.02 },
        { "WearPacePenalty", 0.10 },
        { "ScrappedPaceMultiplier", 1.5 },
        { "FuelPerLapLiters", 8.0 },
        { "WindPaceFactor", 0.05 },
        { "CrosswindWearFactor", 0.5 },
        { "PitLaneLossSeconds", 25.0 },
        { "WheelChangeSeconds", 10.0 },
        { "RefuelLitersPerSecond", 3.0 },
        { "FuelPointsPerLiter", 0.1 },
        { "SpareSetPoints", 2.0 },
        { "MountedSetPoints", 2.0 },
        { "BotFuelMarginLaps", 1.0 },
        { "BotWearSwapThreshold", 0.75 },
        { "BotSwapWhenPittingWear", 0.5 },
        { "BotWeatherSwapGain", 0.05 },
        { "BotPushFinalLaps", 3 },
        { "WeatherCoverageThreshold", 0.5 },
        { "CollisionTimePenaltySeconds", 8.0 },
        { "CollisionExtraWear", 0.10 },
        { "WheelLossTimePenaltySeconds", 15.0 },
        { "EngineFailureTimePenaltySeconds", 30.0 },
        { "EventChancePerLap", 0.25 },
        { "EventMinIntensity", 0.3 },
        { "MaxWeatherSpanLaps", 4 },
        { "WeightAccident", 0.5 },
        { "WeightWind", 3.0 },
        { "WeightRain", 2.0 },
        { "WeightSnow", 1.0 },
        { "WeightCollision", 2.0 },
        { "WeightWheelLoss", 2.0 },
        { "WeightEngineFailure", 1.0 },
    };

    private static readonly string[] CollectionProperties =
        ["StartingStock", "Grip", "Wheels", "Efforts", "PositionPoints"];

    [Theory]
    [MemberData(nameof(ScalarDefaults))]
    public void A_scalar_holds_its_contract_default_and_type(string property, object expected)
    {
        var actual = typeof(RulesTable).GetProperty(property)!.GetValue(RulesTable.Default);

        // Boxed equality compares the type too: an int 24 is not a double 24.
        Assert.Equal(expected, actual);
        Assert.IsType(expected.GetType(), actual);
    }

    [Fact]
    public void The_table_has_exactly_the_contract_properties()
    {
        var expected = ScalarDefaults.Select(row => (string)row[0]).Concat(CollectionProperties).Order();
        var actual = typeof(RulesTable)
            .GetProperties(BindingFlags.Public | BindingFlags.Instance)
            .Select(property => property.Name)
            .Order();

        Assert.Equal(expected, actual);
    }

    [Fact]
    public void Default_is_one_shared_instance() => Assert.Same(RulesTable.Default, RulesTable.Default);

    [Fact]
    public void Starting_stock_is_two_sets_of_every_type() => Assert.Equal(
        new Dictionary<WheelType, int> { [WheelType.A] = 2, [WheelType.B] = 2, [WheelType.C] = 2 },
        RulesTable.Default.StartingStock);

    [Theory]
    [InlineData(WheelType.A, Weather.Dry, 1.10)]
    [InlineData(WheelType.A, Weather.Rain, 1.08)]
    [InlineData(WheelType.A, Weather.Snow, 1.15)]
    [InlineData(WheelType.B, Weather.Dry, 1.06)]
    [InlineData(WheelType.B, Weather.Rain, 1.10)]
    [InlineData(WheelType.B, Weather.Snow, 1.30)]
    [InlineData(WheelType.C, Weather.Dry, 1.00)]
    [InlineData(WheelType.C, Weather.Rain, 1.18)]
    [InlineData(WheelType.C, Weather.Snow, 1.28)]
    public void Grip_factor_follows_the_contract_table(WheelType type, Weather weather, double expected) =>
        Assert.Equal(expected, RulesTable.Default.GripFactor(type, weather));

    [Theory]
    [InlineData(WheelType.A, 0.07, 0, 235, 0, 80)]
    [InlineData(WheelType.B, 0.055, 220, 260, 10, 150)]
    [InlineData(WheelType.C, 0.04, 0, 260, 0, 1000)]
    public void Wheel_profile_follows_the_contract_table(
        WheelType type, double wear, double minKmh, double maxKmh, double minKm, double maxKm) =>
        Assert.Equal(
            new WheelProfile(wear, new Window(minKmh, maxKmh), new Window(minKm, maxKm)),
            RulesTable.Default.Wheel(type));

    [Theory]
    [InlineData(Effort.Conserve, 1.04, 0.70, 0.85, 210)]
    [InlineData(Effort.Normal, 1.00, 1.00, 1.00, 230)]
    [InlineData(Effort.Push, 0.97, 1.50, 1.15, 250)]
    public void Effort_profile_follows_the_contract_table(
        Effort effort, double time, double wear, double fuel, double speedKmh) =>
        Assert.Equal(new EffortProfile(time, wear, fuel, speedKmh), RulesTable.Default.EffortOf(effort));

    [Fact]
    public void Collections_hold_no_entry_beyond_the_contract()
    {
        Assert.Equal(9, RulesTable.Default.Grip.Count);
        Assert.Equal(3, RulesTable.Default.Wheels.Count);
        Assert.Equal(3, RulesTable.Default.Efforts.Count);
    }

    [Theory]
    [InlineData(1, 25)]
    [InlineData(2, 18)]
    [InlineData(3, 15)]
    [InlineData(4, 12)]
    [InlineData(5, 10)]
    [InlineData(6, 8)]
    [InlineData(7, 6)]
    [InlineData(8, 4)]
    [InlineData(9, 2)]
    [InlineData(10, 1)]
    [InlineData(11, 0)]
    [InlineData(int.MaxValue, 0)]
    public void Points_follow_the_position(int position, int expected) =>
        Assert.Equal(expected, RulesTable.Default.PointsForPosition(position));
}

/// <summary>M01.S02.T01 — lookups, variation by `with`, and immutability.</summary>
public sealed class RulesTableTests
{
    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(int.MinValue)]
    public void Points_refuse_a_position_below_one(int position)
    {
        var error = Assert.Throws<ArgumentOutOfRangeException>(() => RulesTable.Default.PointsForPosition(position));

        Assert.Equal("position", error.ParamName);
    }

    [Fact]
    public void Points_read_the_instance_table()
    {
        var rules = RulesTable.Default with { PositionPoints = [7, 3] };

        Assert.Equal(7, rules.PointsForPosition(1));
        Assert.Equal(3, rules.PointsForPosition(2));
        Assert.Equal(0, rules.PointsForPosition(3));
        Assert.Equal(25, RulesTable.Default.PointsForPosition(1));
    }

    [Fact]
    public void A_missing_key_is_refused_by_every_lookup()
    {
        var rules = RulesTable.Default with
        {
            Grip = new Dictionary<(WheelType, Weather), double> { [(WheelType.A, Weather.Dry)] = 1 },
            Wheels = new Dictionary<WheelType, WheelProfile>(),
            Efforts = new Dictionary<Effort, EffortProfile>(),
        };

        Assert.Throws<KeyNotFoundException>(() => rules.GripFactor(WheelType.A, Weather.Rain));
        Assert.Throws<KeyNotFoundException>(() => rules.GripFactor(WheelType.B, Weather.Dry));
        Assert.Throws<KeyNotFoundException>(() => rules.Wheel(WheelType.A));
        Assert.Throws<KeyNotFoundException>(() => rules.EffortOf(Effort.Normal));
    }

    [Fact]
    public void With_changes_only_the_named_rule_and_leaves_the_default()
    {
        var rules = RulesTable.Default with { TotalLaps = 5 };

        Assert.Equal(5, rules.TotalLaps);
        Assert.Equal(24, RulesTable.Default.TotalLaps);
        Assert.Equal(RulesTable.Default, rules with { TotalLaps = 24 });
    }

    [Fact]
    public void Collections_are_copied_on_the_way_in()
    {
        var stock = new Dictionary<WheelType, int> { [WheelType.A] = 1 };
        var grip = new Dictionary<(WheelType Type, Weather Weather), double> { [(WheelType.A, Weather.Dry)] = 2 };
        var profile = new WheelProfile(0.5, new Window(1, 2), new Window(3, 4));
        var wheels = new Dictionary<WheelType, WheelProfile> { [WheelType.A] = profile };
        var effort = new EffortProfile(1, 2, 3, 4);
        var efforts = new Dictionary<Effort, EffortProfile> { [Effort.Push] = effort };
        var points = new[] { 9 };
        var rules = RulesTable.Default with
        {
            StartingStock = stock,
            Grip = grip,
            Wheels = wheels,
            Efforts = efforts,
            PositionPoints = points,
        };

        stock[WheelType.A] = 99;
        grip[(WheelType.A, Weather.Dry)] = 99;
        wheels.Clear();
        efforts.Clear();
        points[0] = 99;

        Assert.Equal(1, rules.StartingStock[WheelType.A]);
        Assert.Equal(2, rules.GripFactor(WheelType.A, Weather.Dry));
        Assert.Equal(profile, rules.Wheel(WheelType.A));
        Assert.Equal(effort, rules.EffortOf(Effort.Push));
        Assert.Equal([9], rules.PositionPoints);
    }

    [Fact]
    public void Default_collections_refuse_a_change_through_a_downcast()
    {
        var rules = RulesTable.Default;

        AssertReadOnly(rules.StartingStock);
        AssertReadOnly(rules.Grip);
        AssertReadOnly(rules.Wheels);
        AssertReadOnly(rules.Efforts);
        AssertReadOnly(rules.PositionPoints);
    }

    [Fact]
    public void Given_collections_refuse_a_change_through_a_downcast()
    {
        var rules = RulesTable.Default with
        {
            StartingStock = new Dictionary<WheelType, int>(),
            PositionPoints = new List<int> { 1 },
        };

        AssertReadOnly(rules.StartingStock);
        AssertReadOnly(rules.PositionPoints);
    }

    [Fact]
    public void A_null_collection_is_refused_by_name()
    {
        AssertRefused("StartingStock", () => RulesTable.Default with { StartingStock = null! });
        AssertRefused("Grip", () => RulesTable.Default with { Grip = null! });
        AssertRefused("Wheels", () => RulesTable.Default with { Wheels = null! });
        AssertRefused("Efforts", () => RulesTable.Default with { Efforts = null! });
        AssertRefused("PositionPoints", () => RulesTable.Default with { PositionPoints = null! });
    }

    private static void AssertReadOnly<T>(IReadOnlyCollection<T> collection)
    {
        // An array is an ICollection<T> reported as read-only whose items can still be set, so it is ruled out.
        Assert.False(collection is T[]);
        Assert.True(Assert.IsAssignableFrom<ICollection<T>>(collection).IsReadOnly);
    }

    private static void AssertRefused(string name, Func<object?> act) =>
        Assert.Equal(name, Assert.Throws<ArgumentNullException>(act).ParamName);
}

/// <summary>M01.S02.T01 — impossible values are refused by name (FIX-NOTES.md, contract amendments).</summary>
public sealed class RulesTableRefusalTests
{
    private static readonly double[] ImpossibleNumbers =
        [-0.001, double.NaN, double.PositiveInfinity, double.NegativeInfinity];

    private static readonly WheelProfile Wheel = new(0.05, new Window(1, 2), new Window(3, 4));

    private static readonly EffortProfile Effort = new(1, 1, 1, 200);

    public static TheoryData<string> ScalarsOf(Type type)
    {
        var names = new TheoryData<string>();
        foreach (var property in typeof(RulesTable).GetProperties().Where(property => property.PropertyType == type))
        {
            names.Add(property.Name);
        }

        return names;
    }

    public static TheoryData<WheelProfile> ImpossibleWheels
    {
        get
        {
            var profiles = new TheoryData<WheelProfile>
            {
                null!,
                Wheel with { SpeedWindowKmh = new Window(2, 1) },
                Wheel with { DistanceWindowKm = new Window(4, 3) },
            };
            foreach (var number in ImpossibleNumbers)
            {
                profiles.Add(Wheel with { BaseWearPerLap = number });
                profiles.Add(Wheel with { SpeedWindowKmh = new Window(number, 2) });
                profiles.Add(Wheel with { SpeedWindowKmh = new Window(1, number) });
                profiles.Add(Wheel with { DistanceWindowKm = new Window(number, 4) });
                profiles.Add(Wheel with { DistanceWindowKm = new Window(3, number) });
            }

            return profiles;
        }
    }

    public static TheoryData<EffortProfile> ImpossibleEfforts
    {
        get
        {
            var profiles = new TheoryData<EffortProfile> { null! };
            foreach (var number in ImpossibleNumbers)
            {
                profiles.Add(Effort with { TimeFactor = number });
                profiles.Add(Effort with { WearFactor = number });
                profiles.Add(Effort with { FuelFactor = number });
                profiles.Add(Effort with { NominalSpeedKmh = number });
            }

            return profiles;
        }
    }

    [Theory]
    [MemberData(nameof(ScalarsOf), typeof(double))]
    public void A_decimal_rule_is_finite_and_not_negative(string property)
    {
        Assert.All(ImpossibleNumbers, number => AssertRefused(property, () => Set(property, number)));
        Assert.Equal(0.0, Set(property, 0.0));
        Assert.Equal(12.5, Set(property, 12.5));
    }

    [Theory]
    [MemberData(nameof(ScalarsOf), typeof(int))]
    public void A_whole_rule_is_not_negative(string property)
    {
        AssertRefused(property, () => Set(property, -1));
        Assert.Equal(0, Set(property, 0));
        Assert.Equal(12, Set(property, 12));
    }

    [Fact]
    public void Starting_stock_refuses_a_negative_count() => AssertRefused(
        "StartingStock",
        () => RulesTable.Default with { StartingStock = new Dictionary<WheelType, int> { [WheelType.B] = -1 } });

    [Fact]
    public void Grip_refuses_an_impossible_factor() => Assert.All(ImpossibleNumbers, number => AssertRefused(
        "Grip",
        () => RulesTable.Default with
        {
            Grip = new Dictionary<(WheelType, Weather), double> { [(WheelType.A, Weather.Dry)] = number },
        }));

    [Fact]
    public void Position_points_refuse_a_negative_entry() =>
        AssertRefused("PositionPoints", () => RulesTable.Default with { PositionPoints = [5, -1] });

    [Theory]
    [MemberData(nameof(ImpossibleWheels))]
    public void Wheels_refuse_an_impossible_profile(WheelProfile profile) => AssertRefused(
        "Wheels",
        () => RulesTable.Default with
        {
            Wheels = new Dictionary<WheelType, WheelProfile> { [WheelType.A] = Wheel, [WheelType.B] = profile },
        });

    [Theory]
    [MemberData(nameof(ImpossibleEfforts))]
    public void Efforts_refuse_an_impossible_profile(EffortProfile profile) => AssertRefused(
        "Efforts",
        () => RulesTable.Default with
        {
            Efforts = new Dictionary<Effort, EffortProfile>
            {
                [Core.Domain.Effort.Normal] = Effort,
                [Core.Domain.Effort.Push] = profile,
            },
        });

    [Fact]
    public void Zero_and_a_window_of_one_point_are_allowed()
    {
        var wheel = new WheelProfile(0, new Window(0, 0), new Window(5, 5));
        var effort = new EffortProfile(0, 0, 0, 0);
        var rules = RulesTable.Default with
        {
            StartingStock = new Dictionary<WheelType, int> { [WheelType.A] = 0 },
            Grip = new Dictionary<(WheelType, Weather), double> { [(WheelType.A, Weather.Dry)] = 0 },
            Wheels = new Dictionary<WheelType, WheelProfile> { [WheelType.A] = wheel },
            Efforts = new Dictionary<Effort, EffortProfile> { [Core.Domain.Effort.Normal] = effort },
            PositionPoints = [0],
        };

        Assert.Equal(wheel, rules.Wheel(WheelType.A));
        Assert.Equal(effort, rules.EffortOf(Core.Domain.Effort.Normal));
    }

    /// <summary>Runs the property's init accessor on a copy, as `with` does, and reads the value back.</summary>
    private static object? Set(string property, object value)
    {
        var rules = RulesTable.Default with { };
        var info = typeof(RulesTable).GetProperty(property)!;
        info.SetValue(rules, value, BindingFlags.DoNotWrapExceptions, null, null, null);
        return info.GetValue(rules);
    }

    private static void AssertRefused(string name, Func<object?> act) =>
        Assert.Equal(name, Assert.ThrowsAny<ArgumentException>(act).ParamName);
}
