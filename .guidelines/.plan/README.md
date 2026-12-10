# Plan — what comes next

> Only what is **open**. What closed leaves this file and becomes a line in
> [`.changelog/`](../.changelog/). A plan that keeps what was already done stops being a plan and becomes
> a report.

## Authorised by the Regent, not yet built

> Decided in [`.decisions/`](../.decisions/), with the building still pending. Each item says **what
> already exists** and **what is missing** — without that, whoever resumes redoes the survey.

### 1. ⟨short title⟩

⟨what it is, in one paragraph⟩

The material already exists: ⟨what is ready and usable⟩. Missing: ⟨what is missing⟩.

## Open, waiting for the Regent

> Questions an agent **cannot** answer alone. Each line says what it blocks while the answer has not come.

| | |
|---|---|
| Q1 | **Target framework.** README says .NET 8; `CorridaApp/CorridaApp.csproj` is old-style .NET Framework 4.8.1. Blocks any build or test setup. |
| Q2 | **Game core outside WinForms.** A class library + test project would let rules be tested without the UI. A structural change: blocks all tested game logic. |
| Q3 | **Numbers for the rules** (see [`.decisions/`](../.decisions/) 2026-12-10): how much each wheel type gains or loses per weather, how effort turns into wear, fuel per lap, race length, how position is computed from time. Blocks the lap simulation. |
| Q4 | **Multiplayer transport** for host/join (LAN? which protocol?). Blocks the host and join modes; single player does not wait on it. |
| Q5 | **The existing CRUD screens** (drivers, teams, cars): kept as the customisation screens, or replaced? Blocks UI work, not the core. |
| Q6 | **Network access for builds**: `builds.dotnet.microsoft.com` is blocked in the cloud environment, so cloud runs cannot build or test C#. |

## Put off by decision, not by oversight

> The difference matters: put off has a reason and a date, forgotten has neither. Without this section,
> whoever resumes treats the two as the same thing.

- **⟨what⟩** — ⟨why it waited, and what would unblock it⟩