# CONTRACT — Corrida.Core, M01.S01.T01 -> M02.S03.T01

## Interface contract

- **Range:** the 16 tasks M01.S01.T01-T04, M01.S02.T01-T03, M01.S03.T01-T05, M01.S04.T01, M02.S01.T01,
  M02.S02.T01, M02.S03.T01 of the ladder in `.guidelines/.plan/README.md` ("The ladder (approved by the
  Regent 2026-12-10)").
- **Cited norm:** `.guidelines/.decisions/README.md`, section 2026-12-10, ratified by the Regent.
- **Span:** code inside `Corrida.Core/` only. Each task writes exactly one `.cs` file, the one the File map
  gives it, and touches no other file (no csproj edit, no test file, no file outside `Corrida.Core/`).
- **Status:** seed for a just-in-time run. Every drafted unit is DRAFT/UNVERIFIED until a normal team pass
  verifies it. Drafts write no tests.
- **How to read it:** a card's `contract_parts` names sections of this file. "Signatures: <unit>" means the
  subsection of **Signatures** headed by that unit. A task implements its own subsection exactly. It uses the
  subsections of the units it depends on and never redefines a type another unit owns.
- **Public surface:** exactly the public members listed under Signatures. Private or internal helpers are
  free inside the task's own file. Adding a public member, renaming one or changing a signature is a
  contract mismatch.

## Conventions

- **Target:** `net10.0`, `Nullable` and `ImplicitUsings` enabled. No package references; the BCL only
  (System.Text.Json is in it). File-scoped namespaces.
- **Identifiers** are English. No player-facing text in this range (the pt-BR UI is M03). Exception messages
  are developer-facing English.
- **Immutability:** every type is immutable. Operations return new instances. Collections are exposed as
  `IReadOnlyList<T>` / `IReadOnlyDictionary<TKey,TValue>` and copied on the way in (defensive copy). No static
  mutable state. Classes are `sealed`.
- **Units of measure**, carried in the member name:
  - time in seconds (`...Seconds`), fuel in litres (`...Liters`), distance in kilometres (`...Km`), speed in
    km/h (`...Kmh`);
  - wear is a fraction in [0, 1] (0 new, 1 scrapped); wind force and event intensity are in [0, 1];
  - multipliers named `...Factor` / `...Multiplier` are pure numbers applied by multiplication.
- **Numbering:** laps and positions are 1-based, cells 0-based. A "round" is one lap for every running car.
- **Numbers:** every tunable number lives only in `RulesTable` (M01.S02.T01) and is read from the instance
  passed in. No other file holds a literal game number. Literals allowed elsewhere: 0, 1, array or enum
  indices, and `EventQueueJson.FormatVersion`.
- **Randomness:** only through an injected `IRandomSource` (M01.S03.T05). Nothing calls `System.Random`, `Guid`,
  `DateTime.Now` or any other ambient source, except `SeededRandom`, which wraps `System.Random(seed)`. The draw
  order of every random operation is part of its contract, so a scripted `IRandomSource` makes tests exact.
- **Errors:**
  - bad argument values -> `ArgumentException` / `ArgumentOutOfRangeException` naming the parameter;
  - null arguments -> `ArgumentNullException`;
  - operations illegal in the current state -> `InvalidOperationException`;
  - malformed JSON -> `EventQueueFormatException`.
  An operation that throws changes nothing.
- **Floating point:** `double` throughout; no rounding inside the core (formatting is the UI's).
- **I/O:** none, except `EventQueueJson.Save` / `Load` (M02.S02.T01).

## Namespace layout

| Namespace | Units | Folder |
|---|---|---|
| `Corrida.Core.Domain` | M01.S01.T01-T04 | `Corrida.Core/Domain/` |
| `Corrida.Core.Rules` | M01.S02.T01-T03 | `Corrida.Core/Rules/` |
| `Corrida.Core.Race` | M01.S03.T01-T05 | `Corrida.Core/Race/` |
| `Corrida.Core.Bots` | M01.S04.T01 | `Corrida.Core/Bots/` |
| `Corrida.Core.Events` | M02.S01.T01, M02.S02.T01, M02.S03.T01 | `Corrida.Core/Events/` |

Root namespace `Corrida.Core`; no type is declared directly in it.

## Shared types

An index only: the declaration of each type is in the owner's Signatures subsection.

| Type | Owner | Used by |
|---|---|---|
| `Weather`, `WheelType`, `WindDirection`, `Wind`, `TrackConditions`, `WheelTypeRules` | M01.S01.T01 | S01.T02, S01.T03, S02.*, S03.T01, S03.T02, S04.T01, M02.* |
| `WheelSet` | M01.S01.T02 | S01.T03, S02.T02, S02.T03, S03.T01, S03.T02, S03.T04, S04.T01 |
| `Effort`, `WheelStock`, `CarResources`, `Car` | M01.S01.T03 | S02.*, S03.T01, S03.T02, S03.T04, S04.T01 |
| `TeamId`, `Colour`, `TeamColours`, `TeamIdentity` | M01.S01.T04 | S03.*, S04.T01, M02.* |
| `RulesTable`, `Window`, `WheelProfile`, `EffortProfile` | M01.S02.T01 | everything after it |
| `BoxOrder`, `BoxOrderProblem`, `BoxResult`, `BoxService` | M01.S03.T02 | S03.T01, S04.T01 |
| `RaceSetup`, `RaceState`, `CarEntry`, `RetirementReason`, `TeamIncident`, `RoundModifiers` | M01.S03.T01 | S03.T03, S03.T04, S04.T01, M02.S01.T01 |
| `Standing`, `Standings` | M01.S03.T03 | S03.T04, M02.S01.T01 |
| `IRandomSource`, `SeededRandom`, `Grid` | M01.S03.T05 | M02.S01.T01, M02.S03.T01 |
| `EventKind`, `LapCell`, `CellRange`, `RaceEvent`, `EventEffects` | M02.S01.T01 | M02.S02.T01, M02.S03.T01 |

**The engine hook.** M01 knows nothing of backstage events. `RaceState.NextRound` takes a `RoundModifiers`
(an optional conditions override plus per-team `TeamIncident`s), and M02's `EventEffects` produces one.

## Signatures

Bodies are elided. Behaviour bullets are part of the contract.

### M01.S01.T01 — weather and wheel types

```csharp
namespace Corrida.Core.Domain;

public enum Weather { Dry, Rain, Snow }
public enum WheelType { A, B, C }
public enum WindDirection { Headwind, Tailwind, Crosswind }

public readonly record struct Wind
{
    public Wind(WindDirection direction, double force);
    public WindDirection Direction { get; }
    public double Force { get; }
    public static Wind Calm { get; }
}

public readonly record struct TrackConditions(Weather Weather, Wind Wind)
{
    public static TrackConditions DryCalm { get; }
}

public static class WheelTypeRules
{
    public static bool IsSuitedFor(this WheelType type, Weather weather);
}
```

- `Wind`: `force` outside [0, 1] -> `ArgumentOutOfRangeException`. `Calm` is (Headwind, 0) and equals
  `default(Wind)`.
- `DryCalm` = (Dry, Calm).
- `IsSuitedFor`: A suits Rain and Snow, B suits Rain, C suits every weather. False otherwise.

### M01.S01.T02 — wheel set with wear

```csharp
namespace Corrida.Core.Domain;

public sealed record WheelSet
{
    public WheelSet(WheelType type, double wear, double distanceKm);
    public WheelType Type { get; }
    public double Wear { get; }
    public double DistanceKm { get; }
    public bool IsScrapped { get; }
    public double RemainingLife { get; }
    public static WheelSet New(WheelType type);
    public WheelSet WithAddedWear(double wear);
    public WheelSet WithAddedDistance(double distanceKm);
    public WheelSet Scrapped();
}
```

- The constructor throws `ArgumentOutOfRangeException` when `wear` is outside [0, 1] or `distanceKm` < 0.
- `New` = (type, 0, 0). `IsScrapped` is `Wear >= 1`. `RemainingLife` is `1 - Wear`.
- `WithAddedWear`: argument < 0 -> `ArgumentOutOfRangeException`; the result is clamped to 1.
- `WithAddedDistance`: argument < 0 -> `ArgumentOutOfRangeException`.
- `Scrapped()` returns the same type and distance with `Wear = 1`.
- Value equality (record).

### M01.S01.T03 — car resources

```csharp
namespace Corrida.Core.Domain;

public enum Effort { Conserve, Normal, Push }

public sealed class WheelStock : IEquatable<WheelStock>
{
    public static WheelStock Empty { get; }
    public static WheelStock Of(IReadOnlyDictionary<WheelType, int> counts);
    public int Count(WheelType type);
    public int Total { get; }
    public bool Has(WheelType type);
    public WheelStock Take(WheelType type);
    public bool Equals(WheelStock? other);
    public override bool Equals(object? obj);
    public override int GetHashCode();
}

public sealed record CarResources
{
    public CarResources(double fuelLiters, WheelStock stock);
    public double FuelLiters { get; }
    public WheelStock Stock { get; }
    public CarResources WithFuel(double fuelLiters);
    public CarResources Burn(double liters);
    public CarResources TakeWheelSet(WheelType type);
}

public sealed record Car(WheelSet Mounted, CarResources Resources, Effort Effort);
```

- `WheelStock` counts unused, new wheel sets per type.
  - `Of` copies its input; a missing type counts 0; a negative count -> `ArgumentOutOfRangeException`.
  - `Has` is `Count > 0`.
  - `Take` returns a stock with one fewer of that type; at count 0 it throws `InvalidOperationException`.
  - Equality is by the count of every `WheelType`.
- `CarResources`:
  - `fuelLiters` < 0 -> `ArgumentOutOfRangeException` (constructor and `WithFuel`).
  - `Burn(liters)`: `liters` < 0 -> `ArgumentOutOfRangeException`; `liters` > `FuelLiters` ->
    `InvalidOperationException`.
  - `TakeWheelSet` is `Stock.Take` wrapped.
- `Car` holds no capacity limit. The tank limit is applied by `BoxService` (M01.S03.T02).

### M01.S01.T04 — team identity

```csharp
namespace Corrida.Core.Domain;

public readonly record struct TeamId
{
    public TeamId(int value);
    public int Value { get; }
    public override string ToString();
}

public readonly record struct Colour(byte R, byte G, byte B)
{
    public static Colour FromHex(string hex);
    public string ToHex();
}

public sealed record TeamColours(Colour Primary, Colour Secondary, Colour Accent);

public sealed record TeamIdentity
{
    public TeamIdentity(TeamId id, string teamName, string pilotName, string sponsorName, string carName, TeamColours colours);
    public TeamId Id { get; }
    public string TeamName { get; }
    public string PilotName { get; }
    public string SponsorName { get; }
    public string CarName { get; }
    public TeamColours Colours { get; }
}
```

- `TeamId`: `value` < 1 -> `ArgumentOutOfRangeException`. `ToString()` returns `Value` in invariant culture.
- `Colour.FromHex` accepts `#RRGGBB` or `RRGGBB`, case-insensitive; anything else -> `FormatException`.
  `ToHex()` returns `#RRGGBB`, uppercase.
- `TeamIdentity` trims every name. A null, empty or whitespace name -> `ArgumentException` naming the
  parameter. There is no length limit in the core.

### M01.S02.T01 — rules table

```csharp
namespace Corrida.Core.Rules;

public readonly record struct Window(double Min, double Max)
{
    public bool Contains(double value);
}

public sealed record WheelProfile(double BaseWearPerLap, Window SpeedWindowKmh, Window DistanceWindowKm);

public sealed record EffortProfile(double TimeFactor, double WearFactor, double FuelFactor, double NominalSpeedKmh);

public sealed record RulesTable
{
    public static RulesTable Default { get; }
    // one { get; init; } property per row of "Rules table defaults", with that name, type and default
    public double GripFactor(WheelType type, Weather weather);
    public WheelProfile Wheel(WheelType type);
    public EffortProfile EffortOf(Effort effort);
    public int PointsForPosition(int position);
}
```

- `Window.Contains` is inclusive at both ends.
- `Default` is `new RulesTable()`; every property's initialiser is its default from the table below. Tests
  vary rules with `with`.
- `GripFactor`, `Wheel` and `EffortOf` look up `Grip`, `Wheels` and `Efforts`. A missing key ->
  `KeyNotFoundException`.
- `PointsForPosition`: `position` < 1 -> `ArgumentOutOfRangeException`; past the end of `PositionPoints` -> 0.

### M01.S02.T02 — lap pace

```csharp
namespace Corrida.Core.Rules;

public static class LapPace
{
    public static double LapSeconds(Car car, TrackConditions conditions, RulesTable rules);
}
```

Let `m = car.Mounted`, `e = rules.EffortOf(car.Effort)`, `w = rules.Wheel(m.Type)`, and `F = conditions.Wind.Force`.

`LapSeconds = BaseLapSeconds × GripFactor(m.Type, conditions.Weather) × e.TimeFactor × speed × distance × wear × wind`

| Factor | Value |
|---|---|
| `speed` | 1 when `w.SpeedWindowKmh.Contains(e.NominalSpeedKmh)`, otherwise `WindowMissPaceFactor` |
| `distance` | 1 when `w.DistanceWindowKm.Contains(m.DistanceKm)`, otherwise `WindowMissPaceFactor` |
| `wear` | `ScrappedPaceMultiplier` when `m.IsScrapped`, otherwise `1 + WearPacePenalty × m.Wear` |
| `wind` | Headwind `1 + WindPaceFactor × F`; Tailwind `1 − WindPaceFactor × F`; Crosswind 1 |

The result is pure and deterministic. The box time and incident penalties are added by `RaceState`, not here.

### M01.S02.T03 — wear and fuel per lap

```csharp
namespace Corrida.Core.Rules;

public static class LapConsumption
{
    public static double FuelForLap(Effort effort, RulesTable rules);
    public static double WearForLap(Car car, TrackConditions conditions, RulesTable rules);
    public static bool HasFuelForLap(Car car, RulesTable rules);
    public static Car Apply(Car car, TrackConditions conditions, RulesTable rules);
}
```

- `FuelForLap = FuelPerLapLiters × EffortOf(effort).FuelFactor`.
- `WearForLap = Wheel(type).BaseWearPerLap × EffortOf(effort).WearFactor × suit × cross`, where:
  - `suit` is 1 when `type.IsSuitedFor(weather)`, otherwise `OffWeatherWearMultiplier`;
  - `cross` is `1 + CrosswindWearFactor × Force` for Crosswind, otherwise 1.
- `HasFuelForLap` is `Resources.FuelLiters >= FuelForLap(car.Effort)`.
- `Apply` returns the car with:
  - fuel burned by `FuelForLap`;
  - the mounted set's wear increased by `WearForLap` (clamped at 1);
  - its distance increased by `LapLengthKm`.
  When `HasFuelForLap` is false it throws `InvalidOperationException`.

### M01.S03.T01 — race state and "next round"

```csharp
namespace Corrida.Core.Race;

public enum RetirementReason { OutOfFuel, Accident }

public sealed record TeamIncident(double TimePenaltySeconds = 0, double ExtraWear = 0, bool ScrapMountedWheels = false, RetirementReason? Retire = null)
{
    public static TeamIncident None { get; }
    public TeamIncident Combine(TeamIncident other);
}

public sealed record RoundModifiers(TrackConditions? Conditions, IReadOnlyDictionary<TeamId, TeamIncident> Incidents)
{
    public static RoundModifiers None { get; }
}

public sealed record RaceSetup(RulesTable Rules, IReadOnlyList<TeamIdentity> Teams, TrackConditions StartingConditions);

public sealed record CarEntry(TeamIdentity Team, Car Car, int GridPosition, int LapsCompleted, double TotalTimeSeconds, double LastLapSeconds, int PitStops, RetirementReason? Retirement)
{
    public TeamId Id { get; }
    public bool IsRunning { get; }
}

public sealed class RaceState
{
    public static RaceState Start(RaceSetup setup, IReadOnlyList<TeamId> gridOrder);
    public RulesTable Rules { get; }
    public TrackConditions BaseConditions { get; }
    public TrackConditions Conditions { get; }
    public int LapsCompleted { get; }
    public int TotalLaps { get; }
    public IReadOnlyList<CarEntry> Entries { get; }
    public bool IsFinished { get; }
    public CarEntry Entry(TeamId team);
    public RaceState NextRound(IReadOnlyDictionary<TeamId, BoxOrder> orders);
    public RaceState NextRound(IReadOnlyDictionary<TeamId, BoxOrder> orders, RoundModifiers modifiers);
}
```

**Supporting types**

- `TeamIncident.Combine` sums `TimePenaltySeconds` and `ExtraWear`, ORs `ScrapMountedWheels`, and keeps the
  first non-null `Retire` (`this` before `other`).
- `RoundModifiers.None` is (null, empty).
- `CarEntry.Id` is `Team.Id`. `IsRunning` is `Retirement is null`.

**`Start`**

- Throws `ArgumentException` when:
  - `Teams` is empty or has duplicate ids;
  - `gridOrder` is not a permutation of the team ids;
  - `Rules.TotalLaps` < 1.
- `Entries` follows the grid order, with `GridPosition` = index + 1 and `TotalTimeSeconds` =
  `(GridPosition − 1) × GridGapSeconds`.
- Every car is identical: mounted `WheelSet.New(StartingWheelType)`, fuel `StartingFuelLiters`, stock
  `WheelStock.Of(StartingStock)`, effort `StartingEffort`.
- `BaseConditions` = `Conditions` = `StartingConditions`. `LapsCompleted` = 0.

**Accessors**

- `TotalLaps` is `Rules.TotalLaps`.
- `IsFinished` is `LapsCompleted >= TotalLaps` or no entry running.
- `Entry`: an unknown id -> `ArgumentException`.

**`NextRound`** (the one-argument overload uses `RoundModifiers.None`)

1. `IsFinished` -> `InvalidOperationException`.
2. Validate before changing anything. Throw `ArgumentException` for:
   - an order or incident key that is not a team in the race;
   - an order for a retired team;
   - an order where `BoxService.Check(car, order) != None`.
   Incidents for retired teams are ignored.
3. `conditions = modifiers.Conditions ?? BaseConditions`.
4. For each running entry, in grid order:
   - `order = orders[id]` or `BoxOrder.StayOut`.
   - `box = BoxService.Apply(car, order, Rules)`. `PitStops` grows by 1 when `order.IsPitStop`.
   - `incident = Incidents[id]` or `None`:
     - `ScrapMountedWheels` scraps the mounted set;
     - `ExtraWear` > 0 adds wear;
     - `Retire` non-null retires the entry with that reason. The lap is not run: laps and time are unchanged,
       and `LastLapSeconds` = 0.
   - If `!LapConsumption.HasFuelForLap(car, Rules)`, the entry retires with `OutOfFuel` (lap not run).
   - Otherwise:
     - `lap = LapPace.LapSeconds(car, conditions, Rules) + box.TimeCostSeconds + incident.TimePenaltySeconds`;
     - `car = LapConsumption.Apply(car, conditions, Rules)`;
     - `LapsCompleted + 1`, `TotalTimeSeconds + lap`, `LastLapSeconds = lap`.
5. The new state has `LapsCompleted + 1` and `Conditions = conditions`. Base conditions are unchanged.

### M01.S03.T02 — box orders and their time cost

```csharp
namespace Corrida.Core.Race;

public sealed record BoxOrder(WheelType? SwapTo = null, double RefuelLiters = 0, Effort? SetEffort = null)
{
    public static BoxOrder StayOut { get; }
    public bool IsPitStop { get; }
}

public enum BoxOrderProblem { None, NoWheelSetInStock, NegativeRefuel }

public sealed record BoxResult(Car Car, double TimeCostSeconds, double LitersAdded);

public static class BoxService
{
    public static BoxOrderProblem Check(Car car, BoxOrder order);
    public static BoxResult Apply(Car car, BoxOrder order, RulesTable rules);
    public static double TimeCostSeconds(BoxOrder order, double litersAdded, RulesTable rules);
}
```

- `StayOut` = (null, 0, null). `IsPitStop` is `SwapTo != null || RefuelLiters > 0`.
- `Check`:
  - `RefuelLiters < 0` -> `NegativeRefuel`;
  - `SwapTo` set and `!Resources.Stock.Has(SwapTo)` -> `NoWheelSetInStock`;
  - otherwise `None`.
- `Apply`: `Check != None` -> `ArgumentException`. Otherwise:
  - swap: take one set of `SwapTo` from stock and mount `WheelSet.New(SwapTo)`; the removed set is discarded;
  - refuel: `LitersAdded = min(RefuelLiters, TankCapacityLiters − FuelLiters)` (clamped, never negative);
  - `SetEffort` non-null sets the effort.
- `TimeCostSeconds`:
  - 0 when not a pit stop (an effort change alone costs nothing);
  - otherwise `PitLaneLossSeconds + (SwapTo != null ? WheelChangeSeconds : 0) + litersAdded / RefuelLitersPerSecond`.
  `Apply` uses it for `BoxResult.TimeCostSeconds`.

### M01.S03.T03 — standings

```csharp
namespace Corrida.Core.Race;

public sealed record Standing(int Position, TeamId Team, int LapsCompleted, double TotalTimeSeconds, double? GapToLeaderSeconds, RetirementReason? Retirement);

public static class Standings
{
    public static IReadOnlyList<Standing> Of(RaceState state);
}
```

- Every entry appears once, with `Position` 1..n.
- Running entries come first, ordered by `LapsCompleted` descending, then `TotalTimeSeconds` ascending, then
  `GridPosition` ascending.
- Retired entries follow, ordered by the same three keys.
- `GapToLeaderSeconds` is `TotalTimeSeconds − position 1's TotalTimeSeconds` for a running entry with the
  leader's lap count. Otherwise it is null.

### M01.S03.T04 — race end and score

```csharp
namespace Corrida.Core.Race;

public sealed record ScoreLine(int Position, TeamId Team, bool Finished, int PositionPoints, double ResourcePoints);

public static class RaceScoring
{
    public static IReadOnlyList<ScoreLine> Score(RaceState state);
    public static double ResourcePoints(Car car, RulesTable rules);
}
```

- The end condition is `RaceState.IsFinished` (M01.S03.T01). `Score` on a race that is not finished ->
  `InvalidOperationException`.
- `Score` gives one line per `Standings.Of(state)` row, in that order: the ranking is by position.
  - `Finished` is `Retirement is null`.
  - `PositionPoints` = `Rules.PointsForPosition(Position)` when finished, otherwise 0.
  - `ResourcePoints` = `ResourcePoints(car, Rules)` when finished, otherwise 0.
- `ResourcePoints = FuelLiters × FuelPointsPerLiter + Stock.Total × SpareSetPoints + Mounted.RemainingLife × MountedSetPoints`.
- There is no combined total: position decides, and resources saved is the second figure.

### M01.S03.T05 — seeded randomness and random grid

```csharp
namespace Corrida.Core.Race;

public interface IRandomSource
{
    int NextInt(int minInclusive, int maxExclusive);
    double NextDouble();
}

public sealed class SeededRandom : IRandomSource
{
    public SeededRandom(int seed);
    public int NextInt(int minInclusive, int maxExclusive);
    public double NextDouble();
}

public static class Grid
{
    public static IReadOnlyList<TeamId> Draw(IReadOnlyList<TeamId> teams, IRandomSource random);
}
```

- `SeededRandom` wraps one `System.Random(seed)`. `NextInt` delegates to `Next(min, max)` and `NextDouble`
  returns a value in [0, 1). The same seed gives the same sequence.
- `Grid.Draw`:
  - empty input or duplicate ids -> `ArgumentException`;
  - copies the input and runs a Fisher–Yates shuffle: for `i` from `n − 1` down to 1, `j = random.NextInt(0, i + 1)`, swap `i` and `j`.
  That makes exactly `n − 1` draws, in that order. The input is not modified.

### M01.S04.T01 — bot box strategy

```csharp
namespace Corrida.Core.Bots;

public static class BotStrategy
{
    public static BoxOrder Decide(RaceState state, TeamId team);
    public static IReadOnlyDictionary<TeamId, BoxOrder> DecideAll(RaceState state, IEnumerable<TeamId> bots);
}
```

**`Decide`**

- Throws `InvalidOperationException` when the state is finished or the team is retired, and
  `ArgumentException` for an unknown team.
- It is deterministic and uses no randomness. It reads `state.Conditions` (the last lap run) and nothing of
  the future.
- Let `R = state.Rules`, `car = Entry(team).Car`, `lapsLeft = TotalLaps − LapsCompleted`. Then:
  1. `effort = lapsLeft <= BotPushFinalLaps ? Push : Normal`.
  2. `perLap = LapConsumption.FuelForLap(effort, R)`. `fuelStop = FuelLiters < perLap × (1 + BotFuelMarginLaps) && FuelLiters < perLap × lapsLeft`.
  3. `best` = the type with `Stock.Has(type)` and the lowest `GripFactor(type, state.Conditions.Weather)`.
     Ties go to the lower `BaseWearPerLap`; with no stock, `best` is null.
  4. `swap = best != null && (lapsLeft >= 2 || Mounted.IsScrapped)` and at least one of:
     - `Mounted.Wear >= BotWearSwapThreshold`;
     - `best != Mounted.Type && GripFactor(Mounted.Type) − GripFactor(best) >= BotWeatherSwapGain`;
     - `fuelStop && Mounted.Wear >= BotSwapWhenPittingWear`.
  5. `refuel = (fuelStop || (swap && FuelLiters < perLap × lapsLeft)) ? max(0, min(TankCapacityLiters − FuelLiters, perLap × (lapsLeft + BotFuelMarginLaps) − FuelLiters)) : 0`.
  6. Return `new BoxOrder(swap ? best : null, refuel, effort != car.Effort ? effort : null)`.

**`DecideAll`** returns `Decide` for every listed bot that is running and skips the retired ones.

### M02.S01.T01 — event model and effects

```csharp
namespace Corrida.Core.Events;

public enum EventKind { Accident, Wind, Rain, Snow, Collision, WheelLoss, EngineFailure }

public readonly record struct LapCell : IComparable<LapCell>
{
    public LapCell(int lap, int cell);
    public int Lap { get; }
    public int Cell { get; }
    public int CompareTo(LapCell other);
    public static bool operator <(LapCell left, LapCell right);
    public static bool operator <=(LapCell left, LapCell right);
    public static bool operator >(LapCell left, LapCell right);
    public static bool operator >=(LapCell left, LapCell right);
}

public readonly record struct CellRange
{
    public CellRange(LapCell from, LapCell to);
    public LapCell From { get; }
    public LapCell To { get; }
    public bool Contains(LapCell cell);
    public int CellsCoveredOn(int lap, int cellsPerLap);
}

public sealed record RaceEvent
{
    public RaceEvent(EventKind kind, CellRange range, TeamId? target = null, double intensity = 1.0, WindDirection windDirection = WindDirection.Headwind);
    public EventKind Kind { get; }
    public CellRange Range { get; }
    public TeamId? Target { get; }
    public double Intensity { get; }
    public WindDirection WindDirection { get; }
    public bool IsOneShot { get; }
}

public static class EventEffects
{
    public static RoundModifiers ForNextLap(RaceState state, IReadOnlyList<RaceEvent> events, IRandomSource random);
}
```

**Lap cells and ranges**

- `LapCell`: `lap` < 1 or `cell` < 0 -> `ArgumentOutOfRangeException`. Ordering is lexicographic by (Lap, Cell).
- `CellRange`: `from > to` -> `ArgumentException`. `Contains` is inclusive.
- `CellsCoveredOn(lap, n)` counts the cells `c` in [0, n) with `Contains((lap, c))`.

**`RaceEvent`**

- `intensity` outside [0, 1] -> `ArgumentOutOfRangeException`.
- A `target` on Wind, Rain or Snow -> `ArgumentException`.
- For any kind other than Wind, `windDirection` is stored as Headwind.
- `IsOneShot` is true for Accident, Collision, WheelLoss and EngineFailure.
- Intensity has no effect on Rain or Snow.

**`ForNextLap`**

Throws `InvalidOperationException` when the state is finished. Otherwise, let
`lap = state.LapsCompleted + 1`, `n = Rules.CellsPerLap`, and `coverage(e) = e.Range.CellsCoveredOn(lap, n) / n`.

*Conditions*
- When no Wind, Rain or Snow event has coverage > 0, `Conditions` is null.
- Otherwise `Conditions = new TrackConditions(weather, wind)`, where:
  - `weather` is Snow if any Snow event has `coverage >= WeatherCoverageThreshold`; else Rain if any Rain
    event does; else `BaseConditions.Weather`;
  - `wind` is `new Wind(e.WindDirection, e.Intensity × coverage(e))` for the Wind event with the greatest such
    force (the first one listed on a tie); else `BaseConditions.Wind`.

*Incidents* — one-shot events with `Range.From.Lap == lap`, taken in list order:
- **Resolve the victim.**
  - With `Target` set, the victim is that team if it is running; otherwise the event is skipped.
  - With `Target` null, take the running entries in grid order. If none, skip with no draw. Otherwise
    `victim = running[random.NextInt(0, running.Count)]` (exactly one draw).
- **The effect on the victim:**

| Kind | Incident |
|---|---|
| Accident | `Retire = Accident` |
| Collision | the partner is the running car directly ahead of the victim in `Standings.Of(state)`, or directly behind when the victim leads. No partner -> skipped. Both get `TimePenaltySeconds = CollisionTimePenaltySeconds × Intensity` and `ExtraWear = CollisionExtraWear × Intensity` |
| WheelLoss | `ScrapMountedWheels = true` and `TimePenaltySeconds = WheelLossTimePenaltySeconds × Intensity` |
| EngineFailure | `TimePenaltySeconds = EngineFailureTimePenaltySeconds × Intensity` (no retirement) |

- Several incidents for one team merge with `TeamIncident.Combine`, in list order.

### M02.S02.T01 — JSON event queue

```csharp
namespace Corrida.Core.Events;

public sealed class EventQueueFormatException : FormatException
{
    public EventQueueFormatException(string message, Exception? innerException = null);
}

public static class EventQueueJson
{
    public const int FormatVersion = 1;
    public static string Serialize(IReadOnlyList<RaceEvent> events);
    public static IReadOnlyList<RaceEvent> Deserialize(string json);
    public static void Save(string path, IReadOnlyList<RaceEvent> events);
    public static IReadOnlyList<RaceEvent> Load(string path);
}
```

The format uses System.Text.Json, camelCase property names and camelCase enum strings:

```json
{
  "version": 1,
  "events": [
    { "kind": "rain", "from": { "lap": 3, "cell": 0 }, "to": { "lap": 5, "cell": 3 }, "intensity": 1.0 },
    { "kind": "wind", "from": { "lap": 2, "cell": 1 }, "to": { "lap": 2, "cell": 3 }, "intensity": 0.6, "windDirection": "crosswind" },
    { "kind": "collision", "from": { "lap": 7, "cell": 2 }, "to": { "lap": 7, "cell": 2 }, "target": 2, "intensity": 0.5 }
  ]
}
```

- **Kinds:** `accident`, `wind`, `rain`, `snow`, `collision`, `wheelLoss`, `engineFailure`.
  **Wind directions:** `headwind`, `tailwind`, `crosswind`.
- **Serialize** writes indented JSON with `"version": 1`, keeps list order, and always writes `intensity`. It
  omits `target` when null and `windDirection` unless the kind is wind.
- **Deserialize** is strict:
  - a missing or other `version`, a missing `events`, `kind`, `from` or `to`, an unknown enum string, an
    unknown property (`UnmappedMemberHandling.Disallow`), malformed JSON, or a value the `RaceEvent` /
    `LapCell` / `CellRange` constructors reject all raise `EventQueueFormatException`;
  - the message names the event index and the field;
  - `intensity` defaults to 1.0 and `windDirection` to headwind.
- `Deserialize(Serialize(x))` is equal, element by element, to `x`.
- `Save` / `Load` = `File.WriteAllText` / `File.ReadAllText` (UTF-8) around `Serialize` / `Deserialize`. I/O
  exceptions propagate unchanged.

### M02.S03.T01 — random event generator

```csharp
namespace Corrida.Core.Events;

public static class RandomEventGenerator
{
    public static IReadOnlyList<RaceEvent> Generate(RulesTable rules, IRandomSource random);
}
```

For `lap = 1..TotalLaps`, with draws in exactly this order:

1. `NextDouble() >= EventChancePerLap` -> no event this lap; next lap.
2. Pick the kind: `k = NextDouble() × sumOfWeights`. Walk `EventKind` in declaration order, using the weights
   `WeightAccident, WeightWind, WeightRain, WeightSnow, WeightCollision, WeightWheelLoss, WeightEngineFailure`,
   and take the first kind whose cumulative weight > `k`. When the sum of weights is 0, no event is ever
   generated (no further draws that lap).
3. `cell = NextInt(0, CellsPerLap)`; `from = (lap, cell)`.
4. `intensity = EventMinIntensity + NextDouble() × (1 − EventMinIntensity)`.
5. For Wind, Rain or Snow:
   - `span = NextInt(1, MaxWeatherSpanLaps + 1)`;
   - `to = (min(lap + span − 1, TotalLaps), CellsPerLap − 1)`;
   - Wind only: `direction = (WindDirection)NextInt(0, 3)`.
   For one-shot kinds, `to = from`.
6. Append `new RaceEvent(kind, new CellRange(from, to), null, intensity, direction)`. Every generated event is
   untargeted.

The result is in ascending `From` order. The same rules and the same random sequence give the same list.

## Rules table defaults

The properties of `RulesTable`, in `Corrida.Core.Rules`. These values are the gameplay-first numbers of
**Assumed** and are for the Regent to review.

| Property | Type | Default |
|---|---|---|
| `TotalLaps` | `int` | 24 |
| `LapLengthKm` | `double` | 13.626 |
| `BaseLapSeconds` | `double` | 210.0 |
| `GridGapSeconds` | `double` | 0.5 |
| `CellsPerLap` | `int` | 4 |
| `TankCapacityLiters` | `double` | 90.0 |
| `StartingFuelLiters` | `double` | 90.0 |
| `StartingWheelType` | `WheelType` | C |
| `StartingEffort` | `Effort` | Normal |
| `StartingStock` | `IReadOnlyDictionary<WheelType, int>` | A 2, B 2, C 2 |
| `Grip` | `IReadOnlyDictionary<(WheelType Type, Weather Weather), double>` | grip table below |
| `Wheels` | `IReadOnlyDictionary<WheelType, WheelProfile>` | wheel table below |
| `Efforts` | `IReadOnlyDictionary<Effort, EffortProfile>` | effort table below |
| `OffWeatherWearMultiplier` | `double` | 1.5 |
| `WindowMissPaceFactor` | `double` | 1.04 |
| `WearPacePenalty` | `double` | 0.10 |
| `ScrappedPaceMultiplier` | `double` | 1.5 |
| `FuelPerLapLiters` | `double` | 8.0 |
| `WindPaceFactor` | `double` | 0.05 |
| `CrosswindWearFactor` | `double` | 0.5 |
| `PitLaneLossSeconds` | `double` | 25.0 |
| `WheelChangeSeconds` | `double` | 10.0 |
| `RefuelLitersPerSecond` | `double` | 3.0 |
| `PositionPoints` | `IReadOnlyList<int>` | 25, 18, 15, 12, 10, 8, 6, 4, 2, 1 |
| `FuelPointsPerLiter` | `double` | 0.1 |
| `SpareSetPoints` | `double` | 2.0 |
| `MountedSetPoints` | `double` | 2.0 |
| `BotFuelMarginLaps` | `double` | 1.0 |
| `BotWearSwapThreshold` | `double` | 0.75 |
| `BotSwapWhenPittingWear` | `double` | 0.5 |
| `BotWeatherSwapGain` | `double` | 0.05 |
| `BotPushFinalLaps` | `int` | 3 |
| `WeatherCoverageThreshold` | `double` | 0.5 |
| `CollisionTimePenaltySeconds` | `double` | 8.0 |
| `CollisionExtraWear` | `double` | 0.10 |
| `WheelLossTimePenaltySeconds` | `double` | 15.0 |
| `EngineFailureTimePenaltySeconds` | `double` | 30.0 |
| `EventChancePerLap` | `double` | 0.25 |
| `EventMinIntensity` | `double` | 0.3 |
| `MaxWeatherSpanLaps` | `int` | 4 |
| `WeightAccident` | `double` | 0.5 |
| `WeightWind` | `double` | 3.0 |
| `WeightRain` | `double` | 2.0 |
| `WeightSnow` | `double` | 1.0 |
| `WeightCollision` | `double` | 2.0 |
| `WeightWheelLoss` | `double` | 2.0 |
| `WeightEngineFailure` | `double` | 1.0 |

**Grip** (a lap-time factor; lower is faster):

| | Dry | Rain | Snow |
|---|---|---|---|
| A | 1.10 | 1.08 | 1.15 |
| B | 1.06 | 1.10 | 1.30 |
| C | 1.00 | 1.18 | 1.28 |

**Wheels:**

| Type | BaseWearPerLap | SpeedWindowKmh | DistanceWindowKm |
|---|---|---|---|
| A | 0.07 | 0 – 235 | 0 – 80 |
| B | 0.055 | 220 – 260 | 10 – 150 |
| C | 0.04 | 0 – 260 | 0 – 1000 |

**Efforts:**

| Effort | TimeFactor | WearFactor | FuelFactor | NominalSpeedKmh |
|---|---|---|---|---|
| Conserve | 1.04 | 0.70 | 0.85 | 210 |
| Normal | 1.00 | 1.00 | 1.00 | 230 |
| Push | 0.97 | 1.50 | 1.15 | 250 |

## File map

One task = exactly one file. No two tasks share a file.

| Unit | File | Namespace |
|---|---|---|
| M01.S01.T01 | `Corrida.Core/Domain/Weather.cs` | `Corrida.Core.Domain` |
| M01.S01.T02 | `Corrida.Core/Domain/WheelSet.cs` | `Corrida.Core.Domain` |
| M01.S01.T03 | `Corrida.Core/Domain/Car.cs` | `Corrida.Core.Domain` |
| M01.S01.T04 | `Corrida.Core/Domain/TeamIdentity.cs` | `Corrida.Core.Domain` |
| M01.S02.T01 | `Corrida.Core/Rules/RulesTable.cs` | `Corrida.Core.Rules` |
| M01.S02.T02 | `Corrida.Core/Rules/LapPace.cs` | `Corrida.Core.Rules` |
| M01.S02.T03 | `Corrida.Core/Rules/LapConsumption.cs` | `Corrida.Core.Rules` |
| M01.S03.T01 | `Corrida.Core/Race/RaceState.cs` | `Corrida.Core.Race` |
| M01.S03.T02 | `Corrida.Core/Race/BoxOrder.cs` | `Corrida.Core.Race` |
| M01.S03.T03 | `Corrida.Core/Race/Standings.cs` | `Corrida.Core.Race` |
| M01.S03.T04 | `Corrida.Core/Race/RaceScoring.cs` | `Corrida.Core.Race` |
| M01.S03.T05 | `Corrida.Core/Race/Randomness.cs` | `Corrida.Core.Race` |
| M01.S04.T01 | `Corrida.Core/Bots/BotStrategy.cs` | `Corrida.Core.Bots` |
| M02.S01.T01 | `Corrida.Core/Events/RaceEvent.cs` | `Corrida.Core.Events` |
| M02.S02.T01 | `Corrida.Core/Events/EventQueueJson.cs` | `Corrida.Core.Events` |
| M02.S03.T01 | `Corrida.Core/Events/RandomEventGenerator.cs` | `Corrida.Core.Events` |

The csproj uses default globbing, so no csproj change is needed or allowed.

## Task cards

The cards are `cards.json`, stored beside this file: one card per unit, with the fields `unit`, `file`,
`depends_on`, `contract_parts` and `goal`.

- `cards.json` is the single source of dependencies and goals. This File map is the single source of paths;
  a card's `file` must equal it.
- A card depends on every unit whose types its file uses. The graph is acyclic.
- Two dependencies run against ladder order: **M01.S03.T01 depends on M01.S03.T02** (`NextRound` consumes box
  orders), and the waves draft T02 first. The race end condition lives in M01.S03.T01 (`IsFinished`), because
  `NextRound` needs it; M01.S03.T04 owns the score.
- With one task per module per wave, the range drafts in 15 waves: 1-12 are M01 in dependency order, 13 is
  M01.S04.T01 with M02.S01.T01, 14 is M02.S02.T01 and 15 is M02.S03.T01.

## Assumed

Where the Regent's decisions leave a rule open, the most functional option is taken. Each one is for the
Regent to review.

- What "C generic" means exactly -> C suits every weather and sets the reference pace in Dry (grip 1.00). A suits Rain and Snow; B suits Rain. Outside its weather a type is slower than C and wears ×1.5. So A > B > C holds in Rain; in Snow A > C > B; in Dry C > B > A.
- How effort maps to wear -> three levels, Conserve / Normal / Push, as multiplicative profiles: wear ×0.70 / 1.00 / 1.50, fuel ×0.85 / 1.00 / 1.15, lap time ×1.04 / 1.00 / 0.97. Effort is set by a box order that costs no time.
- What the "speed window" is -> each wheel type has a speed window (km/h), checked against the effort's nominal speed, and a distance window (km), checked against the set's distance at the start of the lap. Each miss multiplies lap time by 1.04. A dislikes Push and loses grip after 80 km. B is cold for its first 10 km and dislikes Conserve. C has no window.
- How wear slows a car -> lap time × (1 + 0.10 × wear). This is what makes dropping a set early pay.
- What a scrapped set (wear 1) does -> the car keeps running at ×1.5 lap time until it is boxed. Wear never retires a car.
- What running out of fuel does -> a car that cannot cover the next lap's fuel retires (OutOfFuel) at the start of that lap.
- What happens to a removed wheel set -> it is discarded. Stock counts only unused new sets.
- What a "round" is -> one lap for every running car. Box orders are given before the round and served at the start of that lap.
- Starting resources, the same for everyone -> 90 L (full tank), a new C set mounted, stock A 2 / B 2 / C 2, effort Normal.
- How a random grid shows on the clock -> grid position p starts (p − 1) × 0.5 s behind.
- Track and pit numbers -> Le Mans-like (the Regent's example): 13.626 km, 210 s base lap, 24 laps, 8 L per lap, 90 L tank. Pit lane 25 s, wheel change 10 s, refuel at 3 L/s (sequential). This forces at least two fuel stops.
- What "position, then resources saved" means for the score -> the ranking is by final position only. Resources saved is a separate figure: fuel × 0.1 + spare sets × 2 + mounted remaining life × 2. There is no combined total.
- Points per position -> 25, 18, 15, 12, 10, 8, 6, 4, 2, 1; 0 past tenth.
- How retired cars score -> they are placed after every finisher and get 0 position points and 0 resource points.
- An invalid box order -> `NextRound` throws `ArgumentException` before changing anything. A refuel above capacity is clamped, not rejected.
- Where "race end" lives -> the end condition is `RaceState.IsFinished` (M01.S03.T01): the lap count is reached or no car is running. M01.S03.T04 scores.
- How M02 reaches the race engine -> through `RoundModifiers` (a conditions override plus per-team incidents) passed to `NextRound`. M01 knows no event types.
- Where event and generator numbers live -> in the single `RulesTable`. The generator weights are named properties (`Weight<Kind>`), because `EventKind` belongs to M02.
- What a lap cell is -> each lap is split into `CellsPerLap` = 4 equal cells. A range runs inclusively from one (lap, cell) to another, ordered lap first.
- How a range acts on weather and wind -> per lap, by the fraction of that lap's cells it covers. Weather switches when at least 50 % is covered, and Snow beats Rain. Wind force = intensity × fraction covered, and the strongest wind wins. With no such event, the lap runs under the base conditions.
- How a range acts on one-shot events (accident, collision, wheel loss, engine failure) -> they fire once, on the lap of the range's first cell.
- What wind is -> a direction (head, tail or cross) and a force in [0, 1]. Headwind and tailwind change lap time by ±5 % × force; crosswind adds +50 % × force to wear.
- What each event does -> accident retires the car. Collision: both cars get +8 s × intensity and +0.10 × intensity wear. Wheel loss scraps the mounted set and adds +15 s × intensity. Engine failure adds +30 s × intensity and does not retire.
- An untargeted event -> the victim is drawn uniformly from the running cars through `IRandomSource`. A collision's partner is the car directly ahead (directly behind when the victim leads).
- A targeted event whose target is retired or unknown -> it has no effect.
- How a bot plays -> a deterministic heuristic. It refuels with a 1-lap margin, swaps at 75 % wear, swaps for weather when grip improves by at least 0.05, swaps while pitting when wear is at least 50 %, and pushes in the last 3 laps. It sees only the last lap's conditions.
- How random events are generated -> for the whole race upfront: a 25 % chance per lap, the kind weighted (accident 0.5, wind 3, rain 2, snow 1, collision 2, wheel loss 2, engine failure 1), intensity in [0.3, 1], weather lasting 1–4 laps, all untargeted.
- The JSON queue format -> a `{version: 1, events: [...]}` envelope in camelCase, read strictly: an unknown property is an error that names the event index and the field.
- Team ids and names -> a team id is a positive int (a seat). Names must be non-blank and are trimmed; there is no length limit in the core.

## Out of this range

Player-facing text, the SVG car and flag, the backstage cell-grid UI (M03), and networking, seats and the join
key (M04). This contract names no type for them.
