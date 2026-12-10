using System.Collections.ObjectModel;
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
        nameof(StartingStock));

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
        nameof(Grip));

    private IReadOnlyDictionary<WheelType, WheelProfile> _wheels = Snapshot(
        new Dictionary<WheelType, WheelProfile>
        {
            [WheelType.A] = new WheelProfile(0.07, new Window(0, 235), new Window(0, 80)),
            [WheelType.B] = new WheelProfile(0.055, new Window(220, 260), new Window(10, 150)),
            [WheelType.C] = new WheelProfile(0.04, new Window(0, 260), new Window(0, 1000)),
        },
        nameof(Wheels));

    private IReadOnlyDictionary<Effort, EffortProfile> _efforts = Snapshot(
        new Dictionary<Effort, EffortProfile>
        {
            [Effort.Conserve] = new EffortProfile(1.04, 0.70, 0.85, 210),
            [Effort.Normal] = new EffortProfile(1.00, 1.00, 1.00, 230),
            [Effort.Push] = new EffortProfile(0.97, 1.50, 1.15, 250),
        },
        nameof(Efforts));

    private IReadOnlyList<int> _positionPoints = Snapshot(
        new[] { 25, 18, 15, 12, 10, 8, 6, 4, 2, 1 },
        nameof(PositionPoints));

    public static RulesTable Default { get; } = new();

    public int TotalLaps { get; init; } = 24;

    public double LapLengthKm { get; init; } = 13.626;

    public double BaseLapSeconds { get; init; } = 210.0;

    public double GridGapSeconds { get; init; } = 0.5;

    public int CellsPerLap { get; init; } = 4;

    public double TankCapacityLiters { get; init; } = 90.0;

    public double StartingFuelLiters { get; init; } = 90.0;

    public WheelType StartingWheelType { get; init; } = WheelType.C;

    public Effort StartingEffort { get; init; } = Effort.Normal;

    public IReadOnlyDictionary<WheelType, int> StartingStock
    {
        get => _startingStock;
        init => _startingStock = Snapshot(value, nameof(StartingStock));
    }

    public IReadOnlyDictionary<(WheelType Type, Weather Weather), double> Grip
    {
        get => _grip;
        init => _grip = Snapshot(value, nameof(Grip));
    }

    public IReadOnlyDictionary<WheelType, WheelProfile> Wheels
    {
        get => _wheels;
        init => _wheels = Snapshot(value, nameof(Wheels));
    }

    public IReadOnlyDictionary<Effort, EffortProfile> Efforts
    {
        get => _efforts;
        init => _efforts = Snapshot(value, nameof(Efforts));
    }

    public double OffWeatherWearMultiplier { get; init; } = 1.5;

    public double WindowMissPaceFactor { get; init; } = 1.04;

    public double WearPacePenalty { get; init; } = 0.10;

    public double ScrappedPaceMultiplier { get; init; } = 1.5;

    public double FuelPerLapLiters { get; init; } = 8.0;

    public double WindPaceFactor { get; init; } = 0.05;

    public double CrosswindWearFactor { get; init; } = 0.5;

    public double PitLaneLossSeconds { get; init; } = 25.0;

    public double WheelChangeSeconds { get; init; } = 10.0;

    public double RefuelLitersPerSecond { get; init; } = 3.0;

    public IReadOnlyList<int> PositionPoints
    {
        get => _positionPoints;
        init => _positionPoints = Snapshot(value, nameof(PositionPoints));
    }

    public double FuelPointsPerLiter { get; init; } = 0.1;

    public double SpareSetPoints { get; init; } = 2.0;

    public double MountedSetPoints { get; init; } = 2.0;

    public double BotFuelMarginLaps { get; init; } = 1.0;

    public double BotWearSwapThreshold { get; init; } = 0.75;

    public double BotSwapWhenPittingWear { get; init; } = 0.5;

    public double BotWeatherSwapGain { get; init; } = 0.05;

    public int BotPushFinalLaps { get; init; } = 3;

    public double WeatherCoverageThreshold { get; init; } = 0.5;

    public double CollisionTimePenaltySeconds { get; init; } = 8.0;

    public double CollisionExtraWear { get; init; } = 0.10;

    public double WheelLossTimePenaltySeconds { get; init; } = 15.0;

    public double EngineFailureTimePenaltySeconds { get; init; } = 30.0;

    public double EventChancePerLap { get; init; } = 0.25;

    public double EventMinIntensity { get; init; } = 0.3;

    public int MaxWeatherSpanLaps { get; init; } = 4;

    public double WeightAccident { get; init; } = 0.5;

    public double WeightWind { get; init; } = 3.0;

    public double WeightRain { get; init; } = 2.0;

    public double WeightSnow { get; init; } = 1.0;

    public double WeightCollision { get; init; } = 2.0;

    public double WeightWheelLoss { get; init; } = 2.0;

    public double WeightEngineFailure { get; init; } = 1.0;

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
        string name)
        where TKey : notnull
    {
        if (source is null)
        {
            throw new ArgumentNullException(name);
        }

        return new ReadOnlyDictionary<TKey, TValue>(new Dictionary<TKey, TValue>(source));
    }

    private static IReadOnlyList<int> Snapshot(IReadOnlyList<int> source, string name)
    {
        if (source is null)
        {
            throw new ArgumentNullException(name);
        }

        return Array.AsReadOnly(source.ToArray());
    }

}
