# Durable approvals, delegation and version safety

M1 and M2 cover v0.1. M3 to M5 are v0.2 targets. Sprint IDs are ordering labels. Estimates are provisional. All product work remains planned.

## M1 • FF01–FF03 • Definition

Exit evidence — Invalid graphs rejected and published versions immutable.

## M2 • FF04–FF09 • Runtime and editor

Exit evidence — Two domains reuse one engine. A decision race emits one transition.

## M3 • FF10–FF11 • Accountability

Exit evidence — No escalation after completion or self-approval by delegation.

## M4 • FF12–FF13 • Parallel decisions

Exit evidence — One join event and a preserved deadline on resume.

## M5 • FF14–FF15 • Operations

Exit evidence — Replay is idempotent at the consumer. Simulation produces no live effect.

## Release review

Use an immutable definition version per instance and a pure transition function. Store state, history and outgoing events together. Isolate time behind TimeProvider. Test two workers and a crash after commit. Parallel joins are v0.2 only.

Record dataset, hardware, concurrency, p50/p95, SQL reads and failed requests. Repeat three times with identical fixtures. Investigate any p95 regression above 15% before promotion. Include a restore rehearsal, owner and stop condition. Separate synthetic evidence from live results.

See [task contracts](BACKLOG.md) and [evidence](TRACKER.md).
