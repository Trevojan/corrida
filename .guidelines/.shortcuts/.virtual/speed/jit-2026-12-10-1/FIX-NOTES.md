# Fix notes — jit-2026-12-10-1

Written by the gating QA; applied by the next wave's DV before its own card.

- **FX-3-1** (wave 3 gate; `Corrida.Core/Domain/Car.cs`, unit M01.S01.T03): make `Car` throw `ArgumentNullException` for a null `Mounted` or `Resources`. Keep the positional record signature `Car(WheelSet Mounted, CarResources Resources, Effort Effort)`, e.g. property initialisers `{ get; init; } = Mounted ?? throw new ArgumentNullException(nameof(Mounted));`. Commit it separately, citing M01.S01.T03.
