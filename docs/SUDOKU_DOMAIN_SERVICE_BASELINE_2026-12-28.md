# Sudoku domain and WebPage service baseline — 2026-12-28

## Evidence identity

- Workflow run: [52232270534](https://github.com/TrentBest/TheSingularityWorkshop.Benchmarks.GUI/actions/runs/52232270534)
- Benchmark source commit: `0ffd797c5d5824537ff6001251ffa5ab297bb625`
- Experiences source commit: `b3758ebc6164fb848cf98c62ec480201309f2137`
- WebPage source commit: `11c37c318c76f817ad18cd2dc714e1b667bc6ec4`
- Runtime: .NET 10.0.16, SDK 10.0.405, x64 RyuJIT AVX-512
- OS: Windows Server 2025 Datacenter, build 26100, hosted Hyper-V VM
- Reported logical processors: 4
- BenchmarkDotNet: 0.14.0
- Workload seeds: 42 and 20261214
- Artifact: `sudoku-domain-service-measurements-52232270534`

This is a hosted CI baseline, not a controlled bare-metal lab result. The host processor model is unavailable in the environment manifest. Results are useful as a repeatable initial reference on this runner class; do not compare them directly to results from another machine or runtime.

## Results

Values below are BenchmarkDotNet means and managed allocation per invocation. Each workload was run with two deterministic seeds.

| Operation | Seed 42 | Seed 20261214 |
|---|---:|---:|
| CreateVariant | 1.774 µs / 4,560 B | 1.689 µs / 4,560 B |
| VerifyUniqueSolution | 11.668 µs / 38,744 B | 11.892 µs / 42,152 B |
| CreateGame | 0.164 µs / 928 B | 0.155 µs / 928 B |
| CandidatesAt | 0.076 µs / 320 B | 0.085 µs / 328 B |
| Conflicts | 0.609 µs / 56 B | 0.599 µs / 56 B |
| DomainSnapshot | 0.159 µs / 376 B | 0.156 µs / 376 B |
| PlayerSnapshot | 2.988 µs / 9,560 B | 2.870 µs / 9,560 B |
| PlayerCandidatesAt | 0.0065 µs / 24 B | 0.106 µs / 416 B |
| CreatePlayerSession | 15.656 µs / 53,656 B | 16.693 µs / 53,656 B |
| EnterAndClear | 0.0175 µs / 0 B | 0.0199 µs / 0 B |

Pencil-mark measurements (single configured cell/symbol workload):

| Operation | Mean | Managed allocation |
|---|---:|---:|
| AddRemoveRoundTrip | 12.81 ns | 0 B |
| SnapshotMarks | 12.59 ns | 88 B |

## Initial interpretation

- Domain puzzle generation is approximately 1.7 µs and 4.56 KB allocated for these seeds.
- Uniqueness verification is the most allocation-heavy measured domain operation (about 38.7–42.2 KB), at about 11.7–11.9 µs.
- Creating a domain game is inexpensive in CPU terms but allocates 928 B.
- The WebPage service snapshot allocates 9.56 KB per call in this baseline. This deserves inspection in the later end-to-end interaction profile, but this isolated measurement does not establish that it is a user-visible bottleneck.
- Constructing a fresh WebPage player service costs about 15.7–16.7 µs and 53.7 KB. This includes its own initial puzzle/session setup; it is not a steady-state interaction cost.
- Candidate results vary substantially between seeds (24 B vs 416 B in the player projection), so workload-specific distributions and representative board states matter.
- The EnterAndClear measurement is a tight same-instance mutation round trip. It is not a full input-to-render interaction and must not be presented as such.

## What this does and does not measure

The harness compiles the actual current source files from the Experiences and WebPage development branches. It measures the domain and service methods listed above. It does **not** measure:

- Browser startup, first meaningful paint, DOM update, or input-to-visible latency.
- Razor component rendering, GUI semantic tree creation, GUI adapter dispatch, or accessibility.
- Renderer or Visualize integration.
- FSM API processing or full experience composition.
- Device GPU work, frame pacing, retained browser memory, or network transfer.

The current static public Sudoku showcase is still a separate JavaScript implementation. These measurements do not benchmark that JavaScript board, and do not imply that it uses the C# domain or Workshop GUI/Renderer/Visualize stack.

## Measurement quality and next improvements

This first pass is a successful isolated domain/service baseline. Before using it for before/after architectural claims:

1. Repeat the same capture several times on the same runner class and report between-run variation.
2. Add state-aware workloads for valid entry, invalid entry, clear, candidate refresh, and full snapshot-to-update sequences; keep setup outside the timed region.
3. Add a GUI-owned semantic tree benchmark only after the exact production Sudoku GUI model exists. Do not substitute a synthetic tree for a Sudoku integration claim.
4. Add a browser-hosted end-to-end measurement with a fixed browser version and repeatable interaction script.
5. Measure Renderer and Visualize separately using their own existing harnesses before any Sudoku integration is claimed.

## Independent WPF harness issue

The same workflow's combined GUI job failed in WPF pipeline diagnostics because the benchmark reflected a three-parameter production `RenderValidated` method using a two-parameter delegate type. The WPF project compiled; the failure was in the measurement harness delegate binding. This has been corrected in a follow-up benchmark-repository commit. The independent Sudoku job succeeded and its artifact was uploaded successfully. This WPF harness correction is not a change to the GUI production renderer.
