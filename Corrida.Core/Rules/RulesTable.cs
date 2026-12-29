using System.Collections.ObjectModel;
using System.Runtime.CompilerServices;
using Corrida.Core.Domain;

namespace Corrida.Core.Rules;

public readonly record struct Window(double Min, double Max)
{
    public bool Contains(double value) => value >= Min && value <= Max;
}

public sealed record WheelProfile(double BaseWearPerLap, Window SpeedWindowKmh, Window DistanceWindowKm);

public sealed record EffortProfile(double TimeFactor, double WearFactor, double FuelFactor, double NominalSpeedKmh);

public sealed record RulesTable
{
    private IReadOnlyDictionary<WheelType, int> _startingStock = Snapshot(
        new Dictionary<WheelType, int> { [WheelType.A] = 2, [WheelType.B] = 2, [WheelType.C] = 2 },
        nameof(StartingStock),
        (count, name) => NotNegative(count, name));

    private IReadOnlyDictionary<(WheelType Type, Weather Weather), double> _grip = Snapshot(
        new Dictionary<(WheelType Type, Weather Weather), double>
        {
            [(WheelType.A, Weather.Dry)] = 1.10,
            [(WheelType.A, Weather.Rain)] = 1.08,
            [(WheelType.A, Weather.Snow)] = 1.15,
            [(WheelType.B, Weather.Dry)] = 1.06,
            [(WheelType.B, Weather.Rain)] = 1.10,
            [(WheelType.B, Weather.Snow)] = 1.30,
            [(WheelType.C, Weather.Dry)] = 1.00,
            [(WheelType.C, Weather.Rain)] = 1.18,
            [(WheelType.C, Weather.Snow)] = 1.28,
        },
        nameof(Grip),
        (factor, name) => NotNegative(factor, name));

    private IReadOnlyDictionary<WheelType, WheelProfile> _wheels = Snapshot(
        new Dictionary<WheelType, WheelProfile>
        {
            [WheelType.A] = new WheelProfile(0.07, new Window(0, 235), new Window(0, 80)),
            [WheelType.B] = new WheelProfile(0.055, new Window(220, 260), new Window(10, 150)),
            [WheelType.C] = new WheelProfile(0.04, new Window(0, 260), new Window(0, 1000)),
        },
        nameof(Wheels),
        CheckWheel);

    private IReadOnlyDictionary<Effort, EffortProfile> _efforts = Snapshot(
        new Dictionary<Effort, EffortProfile>
        {
            [Effort.Conserve] = new EffortProfile(1.04, 0.70, 0.85, 210),
            [Effort.Normal] = new EffortProfile(1.00, 1.00, 1.00, 230),
            [Effort.Push] = new EffortProfile(0.97, 1.50, 1.15, 250),
        },
        nameof(Efforts),
        CheckEffort);

    private IReadOnlyList<int> _positionPoints = Snapshot(
        new[] { 25, 18, 15, 12, 10, 8, 6, 4, 2, 1 },
        nameof(PositionPoints));

    public static RulesTable Default { get; } = new();

    public int TotalLaps { get; init => field = NotNegative(value); } = 24;

    public double LapLengthKm { get; init => field = NotNegative(value); } = 13.626;

    public double BaseLapSeconds { get; init => field = NotNegative(value); } = 210.0;

    public double GridGapSeconds { get; init => field = NotNegative(value); } = 0.5;

    public int CellsPerLap { get; init => field = NotNegative(value); } = 4;

    public double TankCapacityLiters { get; init => field = NotNegative(value); } = 90.0;

    public double StartingFuelLiters { get; init => field = NotNegative(value); } = 90.0;

    public WheelType StartingWheelType { get; init; } = WheelType.C;

    public Effort StartingEffort { get; init; } = Effort.Normal;

    public IReadOnlyDictionary<WheelType, int> StartingStock
    {
        get => _startingStock;
        init => _startingStock = Snapshot(value, nameof(StartingStock), (count, name) => NotNegative(count, name));
    }

    public IReadOnlyDictionary<(WheelType Type, Weather Weather), double> Grip
    {
        get => _grip;
        init => _grip = Snapshot(value, nameof(Grip), (factor, name) => NotNegative(factor, name));
    }

    public IReadOnlyDictionary<WheelType, WheelProfile> Wheels
    {
        get => _wheels;
        init => _wheels = Snapshot(value, nameof(Wheels), CheckWheel);
    }

    public IReadOnlyDictionary<Effort, EffortProfile> Efforts
    {
        get => _efforts;
        init => _efforts = Snapshot(value, nameof(Efforts), CheckEffort);
    }

    public double OffWeatherWearMultiplier { get; init => field = NotNegative(value); } = 1.5;

    public double WindowMissPaceFactor { get; init => field = NotNegative(value); } = 1.02;

    public double WearPacePenalty { get; init => field = NotNegative(value); } = 0.10;

    public double ScrappedPaceMultiplier { get; init => field = NotNegative(value); } = 1.5;

    public double FuelPerLapLiters { get; init => field = NotNegative(value); } = 8.0;

    public double WindPaceFactor { get; init => field = NotNegative(value); } = 0.05;

    public double CrosswindWearFactor { get; init => field = NotNegative(value); } = 0.5;

    public double PitLaneLossSeconds { get; init => field = NotNegative(value); } = 25.0;

    public double WheelChangeSeconds { get; init => field = NotNegative(value); } = 10.0;

    public double RefuelLitersPerSecond { get; init => field = NotNegative(value); } = 3.0;

    public IReadOnlyList<int> PositionPoints
    {
        get => _positionPoints;
        init => _positionPoints = Snapshot(value, nameof(PositionPoints));
    }

    public double FuelPointsPerLiter { get; init => field = NotNegative(value); } = 0.1;

    public double SpareSetPoints { get; init => field = NotNegative(value); } = 2.0;

    public double MountedSetPoints { get; init => field = NotNegative(value); } = 2.0;

    public double BotFuelMarginLaps { get; init => field = NotNegative(value); } = 1.0;

    public double BotWearSwapThreshold { get; init => field = NotNegative(value); } = 0.75;

    public double BotSwapWhenPittingWear { get; init => field = NotNegative(value); } = 0.5;

    public double BotWeatherSwapGain { get; init => field = NotNegative(value); } = 0.05;

    public int BotPushFinalLaps { get; init => field = NotNegative(value); } = 3;

    public double WeatherCoverageThreshold { get; init => field = NotNegative(value); } = 0.5;

    public double CollisionTimePenaltySeconds { get; init => field = NotNegative(value); } = 8.0;

    public double CollisionExtraWear { get; init => field = NotNegative(value); } = 0.10;

    public double WheelLossTimePenaltySeconds { get; init => field = NotNegative(value); } = 15.0;

    public double EngineFailureTimePenaltySeconds { get; init => field = NotNegative(value); } = 30.0;

    public double EventChancePerLap { get; init => field = NotNegative(value); } = 0.25;

    public double EventMinIntensity { get; init => field = NotNegative(value); } = 0.3;

    public int MaxWeatherSpanLaps { get; init => field = NotNegative(value); } = 4;

    public double WeightAccident { get; init => field = NotNegative(value); } = 0.5;

    public double WeightWind { get; init => field = NotNegative(value); } = 3.0;

    public double WeightRain { get; init => field = NotNegative(value); } = 2.0;

    public double WeightSnow { get; init => field = NotNegative(value); } = 1.0;

    public double WeightCollision { get; init => field = NotNegative(value); } = 2.0;

    public double WeightWheelLoss { get; init => field = NotNegative(value); } = 2.0;

    public double WeightEngineFailure { get; init => field = NotNegative(value); } = 1.0;

    public double GripFactor(WheelType type, Weather weather) => Grip[(type, weather)];

    public WheelProfile Wheel(WheelType type) => Wheels[type];

    public EffortProfile EffortOf(Effort effort) => Efforts[effort];

    public int PointsForPosition(int position)
    {
        if (position < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(position), position, "Position must be 1 or greater.");
        }

        var index = position - 1;
        return index < PositionPoints.Count ? PositionPoints[index] : 0;
    }

    private static IReadOnlyDictionary<TKey, TValue> Snapshot<TKey, TValue>(
        IReadOnlyDictionary<TKey, TValue> source,
        string name,
        Action<TValue, string> check)
        where TKey : notnull
    {
        if (source is null)
        {
            throw new ArgumentNullException(name);
        }

        var copy = new Dictionary<TKey, TValue>(source);
        foreach (var value in copy.Values)
        {
            check(value, name);
        }

        return new ReadOnlyDictionary<TKey, TValue>(copy);
    }

    private static IReadOnlyList<int> Snapshot(IReadOnlyList<int> source, string name)
    {
        if (source is null)
        {
            throw new ArgumentNullException(name);
        }

        var copy = source.ToArray();
        foreach (var points in copy)
        {
            NotNegative(points, name);
        }

        return Array.AsReadOnly(copy);
    }

    private static void CheckWheel(WheelProfile profile, string name)
    {
        if (profile is null)
        {
            throw new ArgumentException("A wheel profile must not be null.", name);
        }

        NotNegative(profile.BaseWearPerLap, name);
        CheckWindow(profile.SpeedWindowKmh, name);
        CheckWindow(profile.DistanceWindowKm, name);
    }

    private static void CheckWindow(Window window, string name)
    {
        NotNegative(window.Min, name);
        NotNegative(window.Max, name);
        if (window.Min > window.Max)
        {
            throw new ArgumentOutOfRangeException(name, window, "A window must not end before it starts.");
        }
    }

    private static void CheckEffort(EffortProfile profile, string name)
    {
        if (profile is null)
        {
            throw new ArgumentException("An effort profile must not be null.", name);
        }

        NotNegative(profile.TimeFactor, name);
        NotNegative(profile.WearFactor, name);
        NotNegative(profile.FuelFactor, name);
        NotNegative(profile.NominalSpeedKmh, name);
    }

    private static int NotNegative(int value, [CallerMemberName] string name = "") =>
        value >= 0
            ? value
            : throw new ArgumentOutOfRangeException(name, value, "A rule must not be negative.");

    private static double NotNegative(double value, [CallerMemberName] string name = "") =>
        value >= 0 && double.IsFinite(value)
            ? value
            : throw new ArgumentOutOfRangeException(name, value, "A rule must be finite and not negative.");
}
