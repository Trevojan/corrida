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
| Q7 | **Approve the ladder below** (proposed by the agent, 2026-12-10; not a norm until approved). Blocks the just-in-time run. |
| Q8 | **Create the `plumbing` branch** for just-in-time drafts (DRAFT/UNVERIFIED, verified later by normal passes). The run's rules forbid creating it without the Regent's explicit word. Blocks the just-in-time run. |
| Q9 | **Local multiplayer transport** — the Regent left the choice to the agent. Proposal: TCP with JSON messages, host found by UDP broadcast on the LAN; the host runs the authoritative race. Blocks M04 only. |

### Proposed ladder (awaiting Q7)

Every number the rules need lives in one tunable table (`M01.S02.T01`); a just-in-time run fills it with
gameplay-first values, logged as `assumed` for the Regent to review.

- **M01 — `Corrida.Core`, the race engine (no UI, fully testable)**
  - S01 Domain — T01 weather and wheel types (A rain/snow, B rain, C generic) · T02 wheel set with wear · T03 car resources (fuel, wheel-set stock) · T04 team identity (team, pilot, sponsor, car names; colours)
  - S02 Rules — T01 rules table (all numbers) · T02 lap pace (wheel × weather × effort × speed window) · T03 wear and fuel per lap
  - S03 Race loop — T01 race state and "next round" · T02 box orders (swap wheels, refuel, set effort) and their time cost · T03 standings · T04 race end and score (position, then resources saved) · T05 seeded randomness and random grid
  - S04 Bots — T01 bot box strategy
- **M02 — Backstage events (core)** — S01 event model and effects (accident, wind, rain, snow, collision, wheel loss, engine failure; targeted or not; lap-cell ranges) · S02 JSON event queue · S03 random event generator
- **M03 — WinForms UI in pt-BR** — replaces the CRUD screens: setup with the colour-changing SVG car, race screen with "Próxima rodada", backstage lap-cell grid
- **M04 — Local multiplayer** — host / join, bots fill empty seats, host may stay backstage (waits on Q9)

**Proposed just-in-time range:** `M01.S01.T01 → M02.S03.T01` — the whole core, which the test module can cover.

## Put off by decision, not by oversight

> The difference matters: put off has a reason and a date, forgotten has neither. Without this section,
> whoever resumes treats the two as the same thing.

- **⟨what⟩** — ⟨why it waited, and what would unblock it⟩