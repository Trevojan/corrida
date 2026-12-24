using Corrida.Core.Domain;

namespace Corrida.Core.Tests.Domain;

/// <summary>M01.S01.T04 — team id (CONTRACT.md, Signatures: M01.S01.T04).</summary>
public sealed class TeamIdTests
{
    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(int.MaxValue)]
    public void Id_keeps_a_positive_value(int value) => Assert.Equal(value, new TeamId(value).Value);

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(int.MinValue)]
    public void Id_refuses_a_value_below_one(int value)
    {
        var error = Assert.Throws<ArgumentOutOfRangeException>(() => new TeamId(value));

        Assert.Equal("value", error.ParamName);
        Assert.Equal(value, error.ActualValue);
    }

    [Theory]
    [InlineData(1, "1")]
    [InlineData(1234567, "1234567")]
    public void Id_text_is_the_plain_number(int value, string text) =>
        Assert.Equal(text, new TeamId(value).ToString());

    [Fact]
    public void Ids_are_equal_by_value()
    {
        Assert.Equal(new TeamId(3), new TeamId(3));
        Assert.Equal(new TeamId(3).GetHashCode(), new TeamId(3).GetHashCode());
        Assert.NotEqual(new TeamId(3), new TeamId(4));
    }
}

/// <summary>M01.S01.T04 — colour and hex parsing (CONTRACT.md, Signatures: M01.S01.T04).</summary>
public sealed class ColourTests
{
    [Theory]
    [InlineData("#12ABEF")]
    [InlineData("12ABEF")]
    [InlineData("#12abef")]
    [InlineData("12aBeF")]
    public void FromHex_reads_each_channel_with_or_without_hash_in_any_case(string hex) =>
        Assert.Equal(new Colour(0x12, 0xAB, 0xEF), Colour.FromHex(hex));

    [Theory]
    [InlineData("000000", 0, 0, 0)]
    [InlineData("#FFFFFF", 255, 255, 255)]
    public void FromHex_reads_the_ends_of_the_range(string hex, byte r, byte g, byte b) =>
        Assert.Equal(new Colour(r, g, b), Colour.FromHex(hex));

    [Theory]
    [InlineData("")]
    [InlineData("#")]
    [InlineData("#FFF")]
    [InlineData("12ABE")]
    [InlineData("#12ABE")]
    [InlineData("12ABEF0")]
    [InlineData("#12ABEF00")]
    [InlineData("##12ABEF")]
    [InlineData("##12ABE")]
    [InlineData("12ABEF#")]
    [InlineData("12ABEG")]
    [InlineData("G2ABEF")]
    [InlineData("0x12AB")]
    [InlineData("+1+2+3")]
    [InlineData(" 12ABEF")]
    [InlineData("12ABEF ")]
    [InlineData(" 12ABE")]
    [InlineData("１２ABEF")]
    [InlineData("red")]
    public void FromHex_refuses_anything_else(string hex)
    {
        var error = Assert.Throws<FormatException>(() => Colour.FromHex(hex));

        Assert.Contains($"'{hex}'", error.Message);
    }

    [Fact]
    public void FromHex_refuses_null() =>
        Assert.Equal("hex", Assert.Throws<ArgumentNullException>(() => Colour.FromHex(null!)).ParamName);

    [Theory]
    [InlineData(0x12, 0xAB, 0xEF, "#12ABEF")]
    [InlineData(0, 10, 5, "#000A05")]
    [InlineData(10, 5, 0, "#0A0500")]
    [InlineData(5, 0, 10, "#05000A")]
    public void ToHex_writes_hash_and_six_uppercase_digits(byte r, byte g, byte b, string hex) =>
        Assert.Equal(hex, new Colour(r, g, b).ToHex());

    [Fact]
    public void Every_channel_value_survives_the_round_trip() =>
        Assert.All(Enumerable.Range(0, 256), value =>
        {
            var colour = new Colour((byte)value, (byte)(255 - value), (byte)(value ^ 0x5A));
            Assert.Equal(colour, Colour.FromHex(colour.ToHex()));
        });
}

/// <summary>M01.S01.T04 — team identity (CONTRACT.md, Signatures: M01.S01.T04).</summary>
public sealed class TeamIdentityTests
{
    private static readonly TeamColours Colours =
        new(new Colour(1, 2, 3), new Colour(4, 5, 6), new Colour(7, 8, 9));

    private static TeamIdentity Identity(
        int id = 1,
        string team = "Team",
        string pilot = "Pilot",
        string sponsor = "Sponsor",
        string car = "Car",
        TeamColours? colours = null) =>
        new(new TeamId(id), team, pilot, sponsor, car, colours ?? Colours);

    [Fact]
    public void Identity_keeps_every_part()
    {
        var identity = Identity(id: 7);

        Assert.Equal(new TeamId(7), identity.Id);
        Assert.Equal("Team", identity.TeamName);
        Assert.Equal("Pilot", identity.PilotName);
        Assert.Equal("Sponsor", identity.SponsorName);
        Assert.Equal("Car", identity.CarName);
        Assert.Equal(new Colour(1, 2, 3), identity.Colours.Primary);
        Assert.Equal(new Colour(4, 5, 6), identity.Colours.Secondary);
        Assert.Equal(new Colour(7, 8, 9), identity.Colours.Accent);
    }

    [Fact]
    public void Identity_trims_both_ends_of_every_name_and_keeps_inner_spaces()
    {
        var identity = Identity(team: " Red  Team ", pilot: "\tAna Lima\n", sponsor: "  Oil Co", car: "R 1  ");

        Assert.Equal("Red  Team", identity.TeamName);
        Assert.Equal("Ana Lima", identity.PilotName);
        Assert.Equal("Oil Co", identity.SponsorName);
        Assert.Equal("R 1", identity.CarName);
    }

    [Theory]
    [InlineData("teamName")]
    [InlineData("pilotName")]
    [InlineData("sponsorName")]
    [InlineData("carName")]
    public void Identity_refuses_a_missing_name_and_names_the_parameter(string parameter)
    {
        Assert.All(new[] { null, "", " ", "\t\n" }, name =>
        {
            var error = Assert.ThrowsAny<ArgumentException>(() => Identity(
                team: parameter == "teamName" ? name! : "Team",
                pilot: parameter == "pilotName" ? name! : "Pilot",
                sponsor: parameter == "sponsorName" ? name! : "Sponsor",
                car: parameter == "carName" ? name! : "Car"));

            Assert.Equal(parameter, error.ParamName);
            Assert.Equal(name is null, error is ArgumentNullException);
        });
    }

    [Fact]
    public void Identity_sets_no_length_limit()
    {
        var name = new string('x', 10_000);

        Assert.Equal(name, Identity(team: name).TeamName);
    }

    [Fact]
    public void Identity_refuses_an_unset_id()
    {
        var error = Assert.Throws<ArgumentOutOfRangeException>(
            () => new TeamIdentity(default, "Team", "Pilot", "Sponsor", "Car", Colours));

        Assert.Equal("id", error.ParamName);
        Assert.Equal(default(TeamId), error.ActualValue);
    }

    [Fact]
    public void Identity_refuses_null_colours()
    {
        var error = Assert.Throws<ArgumentNullException>(
            () => new TeamIdentity(new TeamId(1), "Team", "Pilot", "Sponsor", "Car", null!));

        Assert.Equal("colours", error.ParamName);
    }

    [Fact]
    public void Identities_are_equal_by_value_after_trimming()
    {
        var sameColours = new TeamColours(new Colour(1, 2, 3), new Colour(4, 5, 6), new Colour(7, 8, 9));

        Assert.Equal(Identity(), Identity(team: " Team ", colours: sameColours));
        Assert.Equal(Identity().GetHashCode(), Identity(team: " Team ", colours: sameColours).GetHashCode());
    }

    [Fact]
    public void Identities_differ_when_any_part_differs()
    {
        var other = Colours with { Accent = new Colour(0, 0, 0) };

        Assert.All(
            new[]
            {
                Identity(id: 2), Identity(team: "x"), Identity(pilot: "x"), Identity(sponsor: "x"),
                Identity(car: "x"), Identity(colours: other),
            },
            identity => Assert.NotEqual(Identity(), identity));
    }
}
