# BetterFixedMath Benchmarks

BenchmarkDotNet harness for `Fix64` scalar ops, trigonometry, generic-math
dispatch, and `Fix64.Math.cs` helpers. Provides a perf reference point for
detecting future regressions.

## Run all benchmarks

```bash
cd submodules/BetterFixedMath.Net
dotnet run -c Release --project tools/Benchmarks/BetterFixedMath.Benchmarks.csproj -- --filter "*" --exporters json
```

## Run a single benchmark class

```bash
dotnet run -c Release --project tools/Benchmarks/BetterFixedMath.Benchmarks.csproj -- --filter "*ScalarOpBench*"
```

## Baseline

`baselines/baseline-<class>.json` (7 files — 4 Phase 2 + 3 Phase 3) were captured on:

- **CPU:** AMD Ryzen 9 9900X3D (12 physical / 24 logical cores)
- **OS:** Linux 7.0.0-1-cachyos-bore x86_64 (CachyOS)
- **.NET SDK:** 10.0.201 (runtime 10.0.5, RyuJIT AVX-512F+CD+BW+DQ+VL+VBMI)
- **BenchmarkDotNet:** v0.14.0
- **Date:** 2026-04-19 (Phase 2: initial; Phase 3: Vector/Quaternion/Transform added)

To compare against the baseline after a code change, run the same benchmarks
and diff the JSON output (each baseline file contains per-benchmark `Statistics`
objects with `Mean`, `StandardDeviation`, etc.).

## What's measured

- `ScalarOpBench`: `+`, `*`, `/`, `Sqrt` (Fix64 vs `double` baseline).
- `TrigBench`: `Sin`, `Cos`, `Tan`, `Atan2` (Fix64 vs `double` baseline).
- `GenericMathBench`: `INumber<T>`-dispatched `+` vs direct `+`. Confirms the
  JIT devirtualizes generic dispatch.
- `HelperBench`: `Min`, `Max`, `Clamp`, `Lerp`, `SmoothStep` from `Fix64.Math.cs`.
- `VectorOpBench`: `Fix64Vec3` Add/Mul/Dot/Cross/Normalize vs `System.Numerics.Vector3` (N=1024).
- `QuaternionBench`: `Fix64Quaternion` Mul/Rotate/Slerp/Nlerp vs `System.Numerics.Quaternion` (N=1024).
- `TransformBench`: `Fix64Transform3D` TransformPoint/Compose vs `Matrix4x4` multiply + `Vector3.Transform` (N=1024).

## Phase 2 baseline snapshot

For reference, the summary numbers at capture time (N=1024, ns per batch of
1024 operations; "Ratio" vs `double` where applicable):

| Benchmark                      | Mean          | Ratio   | Allocated |
| ------------------------------ | ------------: | ------: | --------: |
| ScalarOpBench.Double_Add       |      371.3 ns |   1.00x |         - |
| ScalarOpBench.Fix64_Add        |      654.9 ns |   1.76x |         - |
| ScalarOpBench.Double_Mul       |      371.2 ns |   1.00x |         - |
| ScalarOpBench.Fix64_Mul        |    1,129.5 ns |   3.04x |         - |
| ScalarOpBench.Double_Div       |      740.5 ns |   1.99x |         - |
| ScalarOpBench.Fix64_Div        |    5,450.9 ns |  14.68x |         - |
| ScalarOpBench.Double_Sqrt      |    1,405.6 ns |   3.79x |         - |
| ScalarOpBench.Fix64_Sqrt       |   17,163.9 ns |  46.23x |         - |
| TrigBench.Double_Sin           |        5.95 us |   1.00x |         - |
| TrigBench.Fix64_Sin            |       68.59 us |  11.53x |         - |
| TrigBench.Double_Cos           |        5.97 us |   1.00x |         - |
| TrigBench.Fix64_Cos            |       65.73 us |  11.05x |         - |
| TrigBench.Double_Tan           |        6.28 us |   1.06x |         - |
| TrigBench.Fix64_Tan            |      137.65 us |  23.14x |         - |
| TrigBench.Double_Atan2         |        8.39 us |   1.41x |         - |
| TrigBench.Fix64_Atan2          |       43.18 us |   7.26x |         - |
| GenericMathBench.Direct_Add    |      648.6 ns |   1.00x |         - |
| GenericMathBench.Generic_Add_Via_INumber | 648.4 ns | 1.00x |         - |
| HelperBench.Min                |      209.4 ns |       - |         - |
| HelperBench.Max                |      253.6 ns |       - |         - |
| HelperBench.Clamp              |      615.2 ns |       - |         - |
| HelperBench.Lerp               |    1,743.0 ns |       - |         - |
| HelperBench.SmoothStep         |    8,181.1 ns |       - |         - |

Notable: `GenericMathBench` confirms `INumber<T>`-dispatched `+` compiles to
byte-identical perf as direct `+` — the JIT fully devirtualizes generic math
constraints for value types.

## Phase 3 baseline snapshot

Captured 2026-04-19. Same host as Phase 2 snapshot.

### VectorOpBench (Fix64Vec3 vs System.Numerics.Vector3)

| Benchmark              |         Mean | Ratio   | Allocated |
| ---------------------- | -----------: | ------: | --------: |
| Double_Add             |     490.4 ns |   1.00x |         - |
| Fix64_Add              |   2,054.9 ns |   4.19x |         - |
| Double_Mul             |     489.8 ns |   1.00x |         - |
| Fix64_Mul              |   3,380.2 ns |   6.89x |         - |
| Double_Dot             |   1,119.1 ns |   2.28x |         - |
| Fix64_Dot              |   3,204.7 ns |   6.54x |         - |
| Double_Cross           |     526.1 ns |   1.07x |         - |
| Fix64_Cross            |   6,011.4 ns |  12.26x |         - |
| Double_Normalize       |   1,469.4 ns |   3.00x |         - |
| Fix64_Normalize        |  85,472.4 ns | 174.31x |         - |

### QuaternionBench (Fix64Quaternion vs System.Numerics.Quaternion)

| Benchmark              |         Mean | Ratio   | Allocated |
| ---------------------- | -----------: | ------: | --------: |
| Double_Mul             |     935.8 ns |   1.00x |         - |
| Fix64_Mul              |  18,074.6 ns |  19.31x |         - |
| Double_Rotate          |   2,294.6 ns |   2.45x |         - |
| Fix64_Rotate           |  25,637.9 ns |  27.40x |         - |
| Double_Slerp           |  10,057.8 ns |  10.75x |         - |
| Fix64_Slerp            | 357,826.0 ns | 382.37x |         - |
| Fix64_Nlerp            |  57,875.8 ns |  61.85x |         - |

### TransformBench (Fix64Transform3D vs Matrix4x4)

| Benchmark              |         Mean | Ratio   | Allocated |
| ---------------------- | -----------: | ------: | --------: |
| Double_TransformPoint  |     755.2 ns |   1.00x |         - |
| Fix64_TransformPoint   |  38,466.2 ns |  50.93x |         - |
| Double_Compose         |   2,292.8 ns |   3.04x |         - |
| Fix64_Compose          | 106,935.3 ns | 141.59x |         - |

Notable observations:

- `Fix64_Normalize` (174x) and `Fix64_Slerp` (382x) are the hot spots. Both
  bottleneck on `Fix64Wide.Sqrt` (bit-by-bit `Int128` sqrt) and the trig
  LUT — acceptable for per-entity use but avoid for per-pixel/per-vertex work.
- `Fix64_Nlerp` is ~6x faster than `Fix64_Slerp` and produces a unit quaternion;
  prefer it when constant angular velocity isn't required.
- `Fix64_TransformPoint` dominates a physics tick — budget ~38µs per transform
  point at 60Hz → <27k point transforms/frame. Use batched ECS systems.
- Zero allocations across all Phase 3 benchmarks — `readonly struct` + no
  boxing as designed.

## Notes

- All benchmarks pre-populate input arrays in `[GlobalSetup]` to keep
  input-generation cost out of the measurement.
- Baseline values use a non-overflow range (±500) to avoid saturation paths
  dominating the measurement.
- No CI integration — re-run manually after non-trivial library changes.
- Transient BDN artifacts (`BenchmarkDotNet.Artifacts/`) are gitignored; only
  the files under `baselines/` are committed.
