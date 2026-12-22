using Corrida.Core.Domain;

namespace Corrida.Core.Tests.Domain;

/// <summary>M01.S01.T02 — wheel set with wear and distance (CONTRACT.md, Signatures: M01.S01.T02).</summary>
public sealed class WheelSetTests
{
    [Theory]
    [InlineData(0.0, 0.0)]
    [InlineData(0.25, 12.5)]
    [InlineData(1.0, 300.0)]
    public void Constructor_keeps_type_wear_and_distance(double wear, double distanceKm)
    {
        var wheels = new WheelSet(WheelType.B, wear, distanceKm);

        Assert.Equal(WheelType.B, wheels.Type);
        Assert.Equal(wear, wheels.Wear);
        Assert.Equal(distanceKm, wheels.DistanceKm);
    }

    [Theory]
    [InlineData(-0.0001)]
    [InlineData(1.0001)]
    [InlineData(double.NaN)]
    [InlineData(double.PositiveInfinity)]
    [InlineData(double.NegativeInfinity)]
    public void Constructor_refuses_wear_outside_unit_interval(double wear)
    {
        var error = Assert.Throws<ArgumentOutOfRangeException>(() => new WheelSet(WheelType.A, wear, 0));

        Assert.Equal("wear", error.ParamName);
    }

    [Theory]
    [InlineData(-0.0001)]
    [InlineData(double.NaN)]
    [InlineData(double.NegativeInfinity)]
    public void Constructor_refuses_negative_distance(double distanceKm)
    {
        var error = Assert.Throws<ArgumentOutOfRangeException>(() => new WheelSet(WheelType.A, 0, distanceKm));

        Assert.Equal("distanceKm", error.ParamName);
    }

    [Theory]
    [InlineData(WheelType.A)]
    [InlineData(WheelType.B)]
    [InlineData(WheelType.C)]
    public void New_is_unworn_and_undriven(WheelType type)
    {
        Assert.Equal(new WheelSet(type, 0, 0), WheelSet.New(type));
    }

    [Theory]
    [InlineData(0.0, 1.0, false)]
    [InlineData(0.25, 0.75, false)]
    [InlineData(0.9999, 0.0001, false)]
    [InlineData(1.0, 0.0, true)]
    public void Remaining_life_and_scrapped_follow_wear(double wear, double remaining, bool scrapped)
    {
        var wheels = new WheelSet(WheelType.C, wear, 0);

        Assert.Equal(remaining, wheels.RemainingLife, 12);
        Assert.Equal(scrapped, wheels.IsScrapped);
    }

    [Theory]
    [InlineData(0.0, 0.25)]
    [InlineData(0.5, 0.75)]
    [InlineData(0.75, 1.0)]
    [InlineData(5.0, 1.0)]
    [InlineData(double.PositiveInfinity, 1.0)]
    public void WithAddedWear_adds_and_clamps_to_one(double added, double expected)
    {
        var wheels = new WheelSet(WheelType.B, 0.25, 40);

        Assert.Equal(new WheelSet(WheelType.B, expected, 40), wheels.WithAddedWear(added));
        Assert.Equal(new WheelSet(WheelType.B, 0.25, 40), wheels);
    }

    [Theory]
    [InlineData(-0.0001)]
    [InlineData(double.NaN)]
    public void WithAddedWear_refuses_a_negative_argument(double added)
    {
        var wheels = new WheelSet(WheelType.B, 0.25, 40);

        var error = Assert.Throws<ArgumentOutOfRangeException>(() => wheels.WithAddedWear(added));

        Assert.Equal("wear", error.ParamName);
        Assert.StartsWith("Added wear", error.Message);
    }

    [Theory]
    [InlineData(0.0, 40.0)]
    [InlineData(5.5, 45.5)]
    public void WithAddedDistance_accumulates_kilometres(double added, double expected)
    {
        var wheels = new WheelSet(WheelType.B, 0.25, 40);

        Assert.Equal(new WheelSet(WheelType.B, 0.25, expected), wheels.WithAddedDistance(added));
        Assert.Equal(new WheelSet(WheelType.B, 0.25, 40), wheels);
    }

    [Theory]
    [InlineData(-0.0001)]
    [InlineData(double.NaN)]
    public void WithAddedDistance_refuses_a_negative_argument(double added)
    {
        var wheels = new WheelSet(WheelType.B, 0.25, 40);

        var error = Assert.Throws<ArgumentOutOfRangeException>(() => wheels.WithAddedDistance(added));

        Assert.Equal("distanceKm", error.ParamName);
        Assert.StartsWith("Added distance", error.Message);
    }

    [Fact]
    public void Scrapped_keeps_type_and_distance_at_full_wear()
    {
        var wheels = new WheelSet(WheelType.B, 0.25, 40);

        Assert.Equal(new WheelSet(WheelType.B, 1, 40), wheels.Scrapped());
        Assert.Equal(new WheelSet(WheelType.B, 0.25, 40), wheels);
    }

    [Fact]
    public void Equality_is_by_value()
    {
        var wheels = new WheelSet(WheelType.B, 0.25, 40);

        Assert.Equal(new WheelSet(WheelType.B, 0.25, 40), wheels);
        Assert.NotEqual(new WheelSet(WheelType.C, 0.25, 40), wheels);
        Assert.NotEqual(new WheelSet(WheelType.B, 0.5, 40), wheels);
        Assert.NotEqual(new WheelSet(WheelType.B, 0.25, 41), wheels);
    }
}
