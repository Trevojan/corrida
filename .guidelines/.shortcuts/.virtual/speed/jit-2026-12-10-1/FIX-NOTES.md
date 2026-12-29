# Fix notes — jit-2026-12-10-1

Written by the gating QA; applied by the next wave's DV before its own card.

- **FX-3-1** (wave 3 gate; `Corrida.Core/Domain/Car.cs`, unit M01.S01.T03): make `Car` throw `ArgumentNullException` for a null `Mounted` or `Resources`. Keep the positional record signature `Car(WheelSet Mounted, CarResources Resources, Effort Effort)`, e.g. property initialisers `{ get; init; } = Mounted ?? throw new ArgumentNullException(nameof(Mounted));`. Commit it separately, citing M01.S01.T03.
- **FX-5-1** (wave 5 gate; `Corrida.Core/Rules/RulesTable.cs`, unit M01.S02.T01): make the copies of `StartingStock`, `Grip`, `Wheels`, `Efforts` and `PositionPoints` truly read-only — wrap them with `new ReadOnlyDictionary<,>(new Dictionary<,>(source))` and `Array.AsReadOnly(source.ToArray())`, so a downcast can no longer change `RulesTable.Default`. Keep every property type, name and default unchanged. Commit it separately, citing M01.S02.T01.
- **FX-8-1** (wave 8 gate; `Corrida.Core/Race/BoxOrder.cs`, unit M01.S03.T02): in `BoxService.Check`, return `NegativeRefuel` when `RefuelLiters` is negative **or NaN** (write the test as `!(order.RefuelLiters >= 0)`), so every order `Check` passes succeeds in `Apply`. Change nothing else. Commit it separately, citing M01.S03.T02.
- **FX-9-1** (wave 9 gate; `Corrida.Core/Race/RaceState.cs`, unit M01.S03.T01): wrap the incidents copy in `RoundModifiers` with `new ReadOnlyDictionary<TeamId, TeamIncident>(new Dictionary<TeamId, TeamIncident>(…))`, so a downcast can no longer change the shared `RoundModifiers.None`. Keep the record's signature and everything else unchanged. Commit it separately, citing M01.S03.T01.

## Contract amendments (CONTRACT.md is written once; amendments live here)

- From FX-8-1: `BoxService.Check` reads "`RefuelLiters` < 0 **or NaN** -> `NegativeRefuel`". **Assumed**, for the Regent: NaN refuel -> rejected as `NegativeRefuel`.
- From the verifying pass of M01.S01.T03, decided by the Regent on 2026-12-24:
  - `Car`: a null `Mounted` or `Resources` -> `ArgumentNullException`, in the constructor and in a `with` expression.
  - `WheelStock.Of`: an undefined `WheelType` key -> `ArgumentOutOfRangeException`, whatever its count.
  - `CarResources`: `fuelLiters` that is NaN or infinite -> `ArgumentOutOfRangeException` (constructor and `WithFuel`).
- From the verifying pass of M01.S01.T04, decided by the Regent on 2026-12-24:
  - `TeamIdentity`: an unset `id` (`default(TeamId)`) -> `ArgumentOutOfRangeException`.
- From the verifying pass of M01.S02.T02, decided by the Regent on 2026-12-26:
  - `RulesTable.WindowMissPaceFactor`: the default is 1.02 (rules table defaults, and "each miss" in **Assumed**), so Push on type A pays on a short stint.
- From the verifying pass of M01.S02.T03, decided by the Regent on 2026-12-29:
  - `HasFuelForLap`: a tank short of `FuelForLap` by at most 1e-9 L, the rounding left by burning lap by lap, still
    runs the lap, and `Apply` then empties it. The tolerance is a rounding guard, not a game number, so it lives in
    `LapConsumption.cs` and not in `RulesTable`.
- From the verifying pass of M01.S02.T01, decided by the Regent on 2026-12-29. `RulesTable` checks every value on the way in, in an initialiser and in a `with` expression, and names the property:
  - a number that is negative, NaN or infinite, on its own or inside a collection -> `ArgumentOutOfRangeException`; 0 is allowed;
  - a window whose `Min` is above its `Max` -> `ArgumentOutOfRangeException`; `Min` equal to `Max` is allowed;
  - a null `WheelProfile` or `EffortProfile` -> `ArgumentException`.
