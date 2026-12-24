using Corrida.Core.Domain;

namespace Corrida.Core.Tests.Domain;

/// <summary>M01.S01.T03 — wheel stock (CONTRACT.md, Signatures: M01.S01.T03).</summary>
public sealed class WheelStockTests
{
    private static WheelStock Stock(int a, int b, int c) => WheelStock.Of(new Dictionary<WheelType, int>
    {
        [WheelType.A] = a,
        [WheelType.B] = b,
        [WheelType.C] = c,
    });

    [Fact]
    public void Empty_holds_no_set_of_any_type()
    {
        Assert.Equal(0, WheelStock.Empty.Total);
        Assert.All(Enum.GetValues<WheelType>(), type =>
        {
            Assert.Equal(0, WheelStock.Empty.Count(type));
            Assert.False(WheelStock.Empty.Has(type));
        });
    }

    [Fact]
    public void Of_keeps_the_count_of_each_type()
    {
        var stock = Stock(1, 2, 3);

        Assert.Equal(1, stock.Count(WheelType.A));
        Assert.Equal(2, stock.Count(WheelType.B));
        Assert.Equal(3, stock.Count(WheelType.C));
        Assert.Equal(6, stock.Total);
    }

    [Fact]
    public void Of_counts_a_missing_type_as_zero()
    {
        var stock = WheelStock.Of(new Dictionary<WheelType, int> { [WheelType.B] = 2 });

        Assert.Equal(Stock(0, 2, 0), stock);
        Assert.Equal(0, stock.Count(WheelType.A));
        Assert.Equal(2, stock.Total);
    }

    [Fact]
    public void Of_copies_its_input()
    {
        var counts = new Dictionary<WheelType, int> { [WheelType.A] = 1 };
        var stock = WheelStock.Of(counts);

        counts[WheelType.A] = 9;
        counts[WheelType.B] = 9;

        Assert.Equal(Stock(1, 0, 0), stock);
    }

    [Theory]
    [InlineData(WheelType.A)]
    [InlineData(WheelType.B)]
    [InlineData(WheelType.C)]
    public void Of_refuses_a_negative_count(WheelType type)
    {
        var counts = new Dictionary<WheelType, int> { [type] = -1 };

        var error = Assert.Throws<ArgumentOutOfRangeException>(() => WheelStock.Of(counts));

        Assert.Equal("counts", error.ParamName);
    }

    [Theory]
    [InlineData(-1, 4)]
    [InlineData(3, 4)]
    [InlineData(3, 0)]
    public void Of_refuses_an_undefined_type(int type, int count)
    {
        var counts = new Dictionary<WheelType, int> { [WheelType.A] = 1, [(WheelType)type] = count };

        var error = Assert.Throws<ArgumentOutOfRangeException>(() => WheelStock.Of(counts));

        Assert.Equal("counts", error.ParamName);
    }

    [Fact]
    public void Of_refuses_null()
    {
        var error = Assert.Throws<ArgumentNullException>(() => WheelStock.Of(null!));

        Assert.Equal("counts", error.ParamName);
    }

    [Fact]
    public void Has_is_true_from_the_first_set()
    {
        var stock = Stock(0, 1, 2);

        Assert.False(stock.Has(WheelType.A));
        Assert.True(stock.Has(WheelType.B));
        Assert.True(stock.Has(WheelType.C));
    }

    [Fact]
    public void Take_removes_one_set_of_that_type_only()
    {
        var stock = Stock(2, 2, 2);

        Assert.Equal(Stock(2, 1, 2), stock.Take(WheelType.B));
        Assert.Equal(Stock(2, 2, 2), stock);
    }

    [Fact]
    public void Take_reaches_zero_then_refuses()
    {
        var last = Stock(1, 5, 5).Take(WheelType.A);

        Assert.Equal(Stock(0, 5, 5), last);
        Assert.Throws<InvalidOperationException>(() => last.Take(WheelType.A));
        Assert.Equal(Stock(0, 5, 5), last);
    }

    [Fact]
    public void Equality_is_by_the_count_of_every_type()
    {
        var stock = Stock(1, 2, 3);

        Assert.True(stock.Equals(Stock(1, 2, 3)));
        Assert.True(stock.Equals((object)Stock(1, 2, 3)));
        Assert.Equal(stock.GetHashCode(), Stock(1, 2, 3).GetHashCode());
        Assert.False(stock.Equals(Stock(0, 2, 3)));
        Assert.False(stock.Equals(Stock(1, 0, 3)));
        Assert.False(stock.Equals(Stock(1, 2, 0)));
        Assert.False(stock.Equals((WheelStock?)null));
        Assert.False(stock.Equals((object)"stock"));
    }

    [Fact]
    public void Hash_code_tells_apart_the_same_counts_on_other_types()
    {
        Assert.NotEqual(Stock(1, 2, 3).GetHashCode(), Stock(3, 2, 1).GetHashCode());
    }
}

/// <summary>M01.S01.T03 — fuel and stock carried by a car (CONTRACT.md, Signatures: M01.S01.T03).</summary>
public sealed class CarResourcesTests
{
    private static readonly WheelStock TwoB = WheelStock.Of(new Dictionary<WheelType, int> { [WheelType.B] = 2 });

    private static readonly WheelStock OneB = WheelStock.Of(new Dictionary<WheelType, int> { [WheelType.B] = 1 });

    [Theory]
    [InlineData(0.0)]
    [InlineData(42.5)]
    public void Constructor_keeps_fuel_and_stock(double fuel)
    {
        var resources = new CarResources(fuel, TwoB);

        Assert.Equal(fuel, resources.FuelLiters);
        Assert.Equal(TwoB, resources.Stock);
    }

    [Theory]
    [InlineData(-0.0001)]
    [InlineData(double.NaN)]
    [InlineData(double.NegativeInfinity)]
    [InlineData(double.PositiveInfinity)]
    public void Negative_or_infinite_fuel_is_refused(double fuel)
    {
        var resources = new CarResources(10, TwoB);

        var built = Assert.Throws<ArgumentOutOfRangeException>(() => new CarResources(fuel, TwoB));
        var changed = Assert.Throws<ArgumentOutOfRangeException>(() => resources.WithFuel(fuel));

        Assert.Equal("fuelLiters", built.ParamName);
        Assert.Equal("fuelLiters", changed.ParamName);
    }

    [Fact]
    public void Constructor_refuses_a_null_stock()
    {
        var error = Assert.Throws<ArgumentNullException>(() => new CarResources(10, null!));

        Assert.Equal("stock", error.ParamName);
    }

    [Fact]
    public void WithFuel_replaces_the_fuel_and_keeps_the_stock()
    {
        var resources = new CarResources(10, TwoB);

        Assert.Equal(new CarResources(55, TwoB), resources.WithFuel(55));
        Assert.Equal(new CarResources(10, TwoB), resources);
    }

    [Theory]
    [InlineData(0.0, 10.0)]
    [InlineData(2.5, 7.5)]
    [InlineData(10.0, 0.0)]
    public void Burn_takes_fuel_down_to_an_empty_tank(double liters, double left)
    {
        var resources = new CarResources(10, TwoB);

        Assert.Equal(new CarResources(left, TwoB), resources.Burn(liters));
        Assert.Equal(new CarResources(10, TwoB), resources);
    }

    [Theory]
    [InlineData(-0.0001)]
    [InlineData(double.NaN)]
    public void Burn_refuses_a_negative_amount(double liters)
    {
        var resources = new CarResources(10, TwoB);

        var error = Assert.Throws<ArgumentOutOfRangeException>(() => resources.Burn(liters));

        Assert.Equal("liters", error.ParamName);
    }

    [Theory]
    [InlineData(10.0001)]
    [InlineData(double.PositiveInfinity)]
    public void Burn_refuses_more_than_the_tank_holds(double liters)
    {
        var resources = new CarResources(10, TwoB);

        Assert.Throws<InvalidOperationException>(() => resources.Burn(liters));
        Assert.Equal(new CarResources(10, TwoB), resources);
    }

    [Fact]
    public void TakeWheelSet_takes_from_the_stock_and_keeps_the_fuel()
    {
        var resources = new CarResources(10, TwoB);

        Assert.Equal(new CarResources(10, OneB), resources.TakeWheelSet(WheelType.B));
        Assert.Equal(new CarResources(10, TwoB), resources);
    }

    [Fact]
    public void TakeWheelSet_refuses_a_type_out_of_stock()
    {
        var resources = new CarResources(10, TwoB);

        Assert.Throws<InvalidOperationException>(() => resources.TakeWheelSet(WheelType.A));
    }

    [Fact]
    public void Equality_is_by_value()
    {
        var resources = new CarResources(10, TwoB);

        Assert.NotEqual(new CarResources(11, TwoB), resources);
        Assert.NotEqual(new CarResources(10, OneB), resources);
    }
}

/// <summary>M01.S01.T03 — the car as mounted set, resources and effort (CONTRACT.md, Signatures: M01.S01.T03; FIX-NOTES.md, FX-3-1).</summary>
public sealed class CarTests
{
    private static readonly WheelSet Wheels = WheelSet.New(WheelType.C);

    private static readonly CarResources Resources = new(10, WheelStock.Empty);

    [Theory]
    [InlineData(Effort.Conserve)]
    [InlineData(Effort.Normal)]
    [InlineData(Effort.Push)]
    public void Car_keeps_its_parts(Effort effort)
    {
        var car = new Car(Wheels, Resources, effort);

        Assert.Equal(Wheels, car.Mounted);
        Assert.Equal(Resources, car.Resources);
        Assert.Equal(effort, car.Effort);
    }

    [Fact]
    public void Effort_runs_from_conserve_to_push()
    {
        Assert.Equal([Effort.Conserve, Effort.Normal, Effort.Push], Enum.GetValues<Effort>());
    }

    [Fact]
    public void Car_refuses_a_null_mounted_set()
    {
        var error = Assert.Throws<ArgumentNullException>(() => new Car(null!, Resources, Effort.Normal));

        Assert.Equal("Mounted", error.ParamName);
    }

    [Fact]
    public void Car_refuses_null_resources()
    {
        var error = Assert.Throws<ArgumentNullException>(() => new Car(Wheels, null!, Effort.Normal));

        Assert.Equal("Resources", error.ParamName);
    }

    [Fact]
    public void With_refuses_null_parts()
    {
        var car = new Car(Wheels, Resources, Effort.Normal);

        var mounted = Assert.Throws<ArgumentNullException>(() => car with { Mounted = null! });
        var resources = Assert.Throws<ArgumentNullException>(() => car with { Resources = null! });

        Assert.Equal("Mounted", mounted.ParamName);
        Assert.Equal("Resources", resources.ParamName);
    }

    [Fact]
    public void Equality_is_by_value_and_with_leaves_the_original()
    {
        var car = new Car(Wheels, Resources, Effort.Normal);
        var pushed = car with { Effort = Effort.Push };

        Assert.Equal(new Car(Wheels, Resources, Effort.Normal), car);
        Assert.Equal(new Car(Wheels, Resources, Effort.Push), pushed);
        Assert.NotEqual(car, pushed);
        Assert.NotEqual(car, car with { Mounted = WheelSet.New(WheelType.A) });
        Assert.NotEqual(car, car with { Resources = Resources.WithFuel(5) });
    }
}
