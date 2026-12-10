# Fix notes — jit-2026-12-10-1

Written by the gating QA; applied by the next wave's DV before its own card.

- **FX-3-1** (wave 3 gate; `Corrida.Core/Domain/Car.cs`, unit M01.S01.T03): make `Car` throw `ArgumentNullException` for a null `Mounted` or `Resources`. Keep the positional record signature `Car(WheelSet Mounted, CarResources Resources, Effort Effort)`, e.g. property initialisers `{ get; init; } = Mounted ?? throw new ArgumentNullException(nameof(Mounted));`. Commit it separately, citing M01.S01.T03.
- **FX-5-1** (wave 5 gate; `Corrida.Core/Rules/RulesTable.cs`, unit M01.S02.T01): make the copies of `StartingStock`, `Grip`, `Wheels`, `Efforts` and `PositionPoints` truly read-only — wrap them with `new ReadOnlyDictionary<,>(new Dictionary<,>(source))` and `Array.AsReadOnly(source.ToArray())`, so a downcast can no longer change `RulesTable.Default`. Keep every property type, name and default unchanged. Commit it separately, citing M01.S02.T01.
