namespace Corrida.Core.Domain;

public sealed record WheelSet
{
    public WheelSet(WheelType type, double wear, double distanceKm)
    {
        if (!(wear >= 0 && wear <= 1))
        {
            throw new ArgumentOutOfRangeException(nameof(wear), wear, "Wear must be within [0, 1].");
        }

        if (!(distanceKm >= 0))
        {
            throw new ArgumentOutOfRangeException(nameof(distanceKm), distanceKm, "Distance must not be negative.");
        }

        Type = type;
        Wear = wear;
        DistanceKm = distanceKm;
    }

    public WheelType Type { get; }

    public double Wear { get; }

    public double DistanceKm { get; }

    public bool IsScrapped => Wear >= 1;

    public double RemainingLife => 1 - Wear;

    public static WheelSet New(WheelType type) => new(type, 0, 0);

    public WheelSet WithAddedWear(double wear)
    {
        if (!(wear >= 0))
        {
            throw new ArgumentOutOfRangeException(nameof(wear), wear, "Added wear must not be negative.");
        }

        return new WheelSet(Type, Math.Min(1, Wear + wear), DistanceKm);
    }

    public WheelSet WithAddedDistance(double distanceKm)
    {
        if (!(distanceKm >= 0))
        {
            throw new ArgumentOutOfRangeException(nameof(distanceKm), distanceKm, "Added distance must not be negative.");
        }

        return new WheelSet(Type, Wear, DistanceKm + distanceKm);
    }

    public WheelSet Scrapped() => new(Type, 1, DistanceKm);
}
