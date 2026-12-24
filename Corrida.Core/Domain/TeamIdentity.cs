using System.Globalization;

namespace Corrida.Core.Domain;

public readonly record struct TeamId
{
    public TeamId(int value)
    {
        if (value < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(value), value, "Team id must be at least 1.");
        }

        Value = value;
    }

    public int Value { get; }

    public override string ToString() => Value.ToString(CultureInfo.InvariantCulture);
}

public readonly record struct Colour(byte R, byte G, byte B)
{
    public static Colour FromHex(string hex)
    {
        ArgumentNullException.ThrowIfNull(hex);

        var digits = hex.StartsWith('#') ? hex[1..] : hex;
        if (digits.Length != 6 || !digits.All(char.IsAsciiHexDigit))
        {
            throw new FormatException($"Colour must be #RRGGBB or RRGGBB, but was '{hex}'.");
        }

        return new Colour(
            Convert.ToByte(digits.Substring(0, 2), 16),
            Convert.ToByte(digits.Substring(2, 2), 16),
            Convert.ToByte(digits.Substring(4, 2), 16));
    }

    public string ToHex() => $"#{R:X2}{G:X2}{B:X2}";
}

public sealed record TeamColours(Colour Primary, Colour Secondary, Colour Accent);

public sealed record TeamIdentity
{
    public TeamIdentity(TeamId id, string teamName, string pilotName, string sponsorName, string carName, TeamColours colours)
    {
        if (id == default)
        {
            throw new ArgumentOutOfRangeException(nameof(id), id, "Team id must be set.");
        }

        ArgumentNullException.ThrowIfNull(colours);

        Id = id;
        TeamName = Trimmed(teamName, nameof(teamName));
        PilotName = Trimmed(pilotName, nameof(pilotName));
        SponsorName = Trimmed(sponsorName, nameof(sponsorName));
        CarName = Trimmed(carName, nameof(carName));
        Colours = colours;
    }

    public TeamId Id { get; }

    public string TeamName { get; }

    public string PilotName { get; }

    public string SponsorName { get; }

    public string CarName { get; }

    public TeamColours Colours { get; }

    private static string Trimmed(string value, string parameterName)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(value, parameterName);
        return value.Trim();
    }
}
