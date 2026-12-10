# jit-2026-12-10-1 — report

```text
jit-2026-12-10-1 · M01.S01.T01 -> M02.S03.T01 · 16/16 drafted (100%) · 15 waves
Waves     1-12: 1 each (M01 in dependency order) · 13: 2 (M01.S04.T01 + M02.S01.T01) · 14: 1 · 15: 1
Gate      every wave: builds, runs; contract mismatches at waves 3, 5, 9 -> FX-3-1, FX-5-1, FX-9-1;
          contract gap at wave 8 -> FX-8-1 (contract amended); all four applied next wave and resolved
Assumed   CONTRACT.md "Assumed" (every rule number and semantics) + FIX-NOTES.md amendment (NaN refuel) — for the Regent
Verify    /regency:team <unit> for each of the 16 units — every unit is DRAFT/UNVERIFIED on plumbing
Models    DV haiku · QA opus (one QA seeded and gated every wave) · PO, DA not dispatched
```

Carried to the verifying passes (from the last gate):
1. `with` bypasses record constructor guards (e.g. `car with { Mounted = null! }`) — decide whether a test pins it.
2. `RulesTable` equality is by collection reference — tests compare values, not tables.
3. Gameplay for the Regent: identical bots finish in grid order in fixed weather and react to weather one lap late.
4. The gate oracles check drafts against the contract, not the contract's numbers against good play.

Defects of the run itself:
- Role agents (po/dv/qa/da) are not installed; general-purpose agents ran with the role files as contract (tool limits not enforced).
- Agent worktrees start from `main`; each DV fast-forwarded to `plumbing` first. Worktrees remain under `.claude/worktrees/` (removal is the Regent's call).
