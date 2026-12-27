# Content registry

**Prepared 27 December 2026, not started.** The registry is a place to compare balance numbers and describe race events. Using it is optional.

## Start it

The [app](https://github.com/Trevojan/generic-simple-registry-app) sits beside this repository and needs Node.js 22.13 or later. From the root of this repository:

```bash
node ../generic-simple-registry-app/app.mjs call .guidelines/.sources/registry/init.json
node ../generic-simple-registry-app/app.mjs check --project corrida
```

The first command creates the empty catalogues in `Registry/` and records `CALL-0001.md` in this folder. Run it once, when the first records are ready to enter, and commit what it writes. From then on every request is its own call, with the request word for word as its `prompt` and without `root`. The app's [README](https://github.com/Trevojan/generic-simple-registry-app/blob/cloud/README.md) lists every key and command.

## What it holds

[`init.json`](init.json) has the fields and links.

| Table | One record is | Where that content is today |
| --- | --- | --- |
| `rules/wheels` | A wheel type and its speed and distance windows | [`RulesTable.cs`](../../../Corrida.Core/Rules/RulesTable.cs) |
| `rules/grip` | One wheel in one weather, edited inside the wheel | The same file |
| `rules/efforts` | Conserve, Normal or Push | The same file |
| `rules/settings` | A single number, such as laps or tank capacity | The same file |
| `events/events` | An event the host can apply | Kinds in [`RaceEvent.cs`](../../../Corrida.Core/Events/RaceEvent.cs); intent in [`.decisions/`](../../.decisions/README.md) |

## Limits

- `RulesTable.cs` holds the values the game uses and its tests check them. A different value in the registry is a proposal until the Regent approves it and the code and tests change together.
- Teams, pilots, cars and sponsors are named by the players in each race, so they are not catalogue content.
- Starting the registry verifies none of the draft units in the work ledger.
