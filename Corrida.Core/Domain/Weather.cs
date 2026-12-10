namespace Corrida.Core.Domain;

public enum Weather { Dry, Rain, Snow }

public enum WheelType { A, B, C }

public enum WindDirection { Headwind, Tailwind, Crosswind }

public readonly record struct Wind
{
    public Wind(WindDirection direction, double force)
    {
        if (!(force >= 0 && force <= 1))
        {
            throw new ArgumentOutOfRangeException(nameof(force), force, "Wind force must be within [0, 1].");
        }

        Direction = direction;
        Force = force;
    }

    public WindDirection Direction { get; }

    public double Force { get; }

    public static Wind Calm { get; } = new(WindDirection.Headwind, 0);
}

public readonly record struct TrackConditions(Weather Weather, Wind Wind)
{
    public static TrackConditions DryCalm { get; } = new(Weather.Dry, Wind.Calm);
}

public static class WheelTypeRules
{
    public static bool IsSuitedFor(this WheelType type, Weather weather) =>
        type switch
        {
            WheelType.A => weather is Weather.Rain or Weather.Snow,
            WheelType.B => weather == Weather.Rain,
            WheelType.C => true,
            _ => false,
        };
}
