using Corrida.Core.Domain;

namespace Corrida.Core.Tests.Domain;

/// <summary>M01.S01.T01 — weather, wheel types, wind and track conditions (CONTRACT.md, Signatures: M01.S01.T01).</summary>
public sealed class WeatherTests
{
    [Theory]
    [InlineData(0.0)]
    [InlineData(0.5)]
    [InlineData(1.0)]
    public void Wind_keeps_direction_and_force_within_bounds(double force)
    {
        var wind = new Wind(WindDirection.Crosswind, force);

        Assert.Equal(WindDirection.Crosswind, wind.Direction);
        Assert.Equal(force, wind.Force);
    }

    [Theory]
    [InlineData(-0.0001)]
    [InlineData(1.0001)]
    [InlineData(double.NaN)]
    [InlineData(double.PositiveInfinity)]
    [InlineData(double.NegativeInfinity)]
    public void Wind_refuses_force_outside_unit_interval(double force)
    {
        var error = Assert.Throws<ArgumentOutOfRangeException>(() => new Wind(WindDirection.Tailwind, force));

        Assert.Equal("force", error.ParamName);
    }

    [Fact]
    public void Calm_is_headwind_at_zero_and_equals_default()
    {
        Assert.Equal(WindDirection.Headwind, Wind.Calm.Direction);
        Assert.Equal(0.0, Wind.Calm.Force);
        Assert.Equal(default(Wind), Wind.Calm);
    }

    [Fact]
    public void Wind_equality_is_by_value()
    {
        Assert.Equal(new Wind(WindDirection.Tailwind, 0.3), new Wind(WindDirection.Tailwind, 0.3));
        Assert.NotEqual(new Wind(WindDirection.Tailwind, 0.3), new Wind(WindDirection.Headwind, 0.3));
        Assert.NotEqual(new Wind(WindDirection.Tailwind, 0.3), new Wind(WindDirection.Tailwind, 0.4));
    }

    [Fact]
    public void DryCalm_is_dry_weather_with_calm_wind()
    {
        Assert.Equal(new TrackConditions(Weather.Dry, Wind.Calm), TrackConditions.DryCalm);
    }

    [Theory]
    [InlineData(WheelType.A, Weather.Dry, false)]
    [InlineData(WheelType.A, Weather.Rain, true)]
    [InlineData(WheelType.A, Weather.Snow, true)]
    [InlineData(WheelType.B, Weather.Dry, false)]
    [InlineData(WheelType.B, Weather.Rain, true)]
    [InlineData(WheelType.B, Weather.Snow, false)]
    [InlineData(WheelType.C, Weather.Dry, true)]
    [InlineData(WheelType.C, Weather.Rain, true)]
    [InlineData(WheelType.C, Weather.Snow, true)]
    public void IsSuitedFor_follows_the_wheel_weather_table(WheelType type, Weather weather, bool suited)
    {
        Assert.Equal(suited, type.IsSuitedFor(weather));
    }

    [Fact]
    public void IsSuitedFor_is_false_for_an_undeclared_wheel_type()
    {
        Assert.False(((WheelType)99).IsSuitedFor(Weather.Rain));
    }

    [Fact]
    public void Vocabularies_hold_exactly_the_decided_members()
    {
        Assert.Equal(new[] { Weather.Dry, Weather.Rain, Weather.Snow }, Enum.GetValues<Weather>());
        Assert.Equal(new[] { WheelType.A, WheelType.B, WheelType.C }, Enum.GetValues<WheelType>());
        Assert.Equal(
            new[] { WindDirection.Headwind, WindDirection.Tailwind, WindDirection.Crosswind },
            Enum.GetValues<WindDirection>());
    }
}
