namespace Corrida.Core.Domain;

public enum Effort { Conserve, Normal, Push }

public sealed class WheelStock : IEquatable<WheelStock>
{
    private readonly IReadOnlyDictionary<WheelType, int> _counts;

    private WheelStock(IReadOnlyDictionary<WheelType, int> counts)
    {
        _counts = counts;
    }

    public static WheelStock Empty { get; } = new(ZeroCounts());

    public static WheelStock Of(IReadOnlyDictionary<WheelType, int> counts)
    {
        if (counts is null)
        {
            throw new ArgumentNullException(nameof(counts));
        }

        foreach (var pair in counts)
        {
            if (!Enum.IsDefined(pair.Key))
            {
                throw new ArgumentOutOfRangeException(nameof(counts), pair.Key, "Wheel type must be a defined one.");
            }

            if (pair.Value < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(counts), pair.Value, "Wheel set count must not be negative.");
            }
        }

        var copy = new Dictionary<WheelType, int>();
        foreach (var type in EveryType())
        {
            copy[type] = counts.TryGetValue(type, out var count) ? count : 0;
        }

        return new WheelStock(copy);
    }

    public int Count(WheelType type) => _counts.TryGetValue(type, out var count) ? count : 0;

    public int Total => _counts.Values.Sum();

    public bool Has(WheelType type) => Count(type) > 0;

    public WheelStock Take(WheelType type)
    {
        if (!Has(type))
        {
            throw new InvalidOperationException($"No unused {type} wheel set is left in stock.");
        }

        var copy = new Dictionary<WheelType, int>(_counts);
        copy[type] = _counts[type] - 1;
        return new WheelStock(copy);
    }

    public bool Equals(WheelStock? other)
    {
        if (other is null)
        {
            return false;
        }

        return EveryType().All(type => Count(type) == other.Count(type));
    }

    public override bool Equals(object? obj) => Equals(obj as WheelStock);

    public override int GetHashCode()
    {
        var hash = new HashCode();
        foreach (var type in EveryType())
        {
            hash.Add(Count(type));
        }

        return hash.ToHashCode();
    }

    private static IEnumerable<WheelType> EveryType() => Enum.GetValues<WheelType>();

    private static Dictionary<WheelType, int> ZeroCounts()
    {
        var counts = new Dictionary<WheelType, int>();
        foreach (var type in EveryType())
        {
            counts[type] = 0;
        }

        return counts;
    }
}

public sealed record CarResources
{
    public CarResources(double fuelLiters, WheelStock stock)
    {
        if (!(fuelLiters >= 0 && double.IsFinite(fuelLiters)))
        {
            throw new ArgumentOutOfRangeException(nameof(fuelLiters), fuelLiters, "Fuel must be finite and not negative.");
        }

        ArgumentNullException.ThrowIfNull(stock);

        FuelLiters = fuelLiters;
        Stock = stock;
    }

    public double FuelLiters { get; }

    public WheelStock Stock { get; }

    public CarResources WithFuel(double fuelLiters) => new(fuelLiters, Stock);

    public CarResources Burn(double liters)
    {
        if (!(liters >= 0))
        {
            throw new ArgumentOutOfRangeException(nameof(liters), liters, "Burned fuel must not be negative.");
        }

        if (liters > FuelLiters)
        {
            throw new InvalidOperationException($"Cannot burn {liters} L with {FuelLiters} L in the tank.");
        }

        return new CarResources(FuelLiters - liters, Stock);
    }

    public CarResources TakeWheelSet(WheelType type) => new(FuelLiters, Stock.Take(type));
}

public sealed record Car(WheelSet Mounted, CarResources Resources, Effort Effort)
{
    public WheelSet Mounted
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(Mounted));
    } = Mounted ?? throw new ArgumentNullException(nameof(Mounted));

    public CarResources Resources
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(Resources));
    } = Resources ?? throw new ArgumentNullException(nameof(Resources));
}
