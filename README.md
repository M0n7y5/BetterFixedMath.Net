# BetterFixedMath.Net

Deterministic Q31.32 fixed-point math for .NET. Same input, same output, on every platform — independent of CPU, OS, or `libm` build.

## Why fixed-point

`float` and `double` arithmetic is **not** bit-identical across platforms. Different CPUs, compilers, and `libm` implementations disagree on the last few bits of `sin`, `pow`, denormals, and FMA rounding. That breaks lockstep multiplayer, replays, hash-driven procedural generation, and any other workload where two machines must reach the *exact* same number from the *exact* same inputs.

`Fix64` is a signed Q31.32 fixed-point type — a 64-bit integer with a 32-bit fractional part. All operations are pure integer arithmetic, so they're deterministic by construction.

| Type        | Range                  | Precision               |
|-------------|------------------------|-------------------------|
| `Fix64`     | ±2,147,483,647         | ~2.33 × 10⁻¹⁰ (2⁻³²)    |
| `Fix64Wide` | ±2⁹⁵ (Int128-backed)   | same fractional precision |

## Quick start

```csharp
using BetterFixedMath;

Fix64 a = (Fix64)1.5;
Fix64 b = Fix64.Pi;
Fix64 c = Fix64.Sqrt(a * b);

double display = (double)c;          // explicit cast; Fix64 ↔ float is never implicit
Fix64 fromText = Fix64.Parse("3.14159");

// Vec3 arithmetic, all deterministic
Fix64Vec3 v = new(Fix64.One, (Fix64)2, (Fix64)3);
Fix64 length = v.Length();           // uses Fix64Wide internally to avoid overflow

// Generic-math: Fix64 implements INumber<T>
static T Sum<T>(ReadOnlySpan<T> xs) where T : INumber<T>
{
    T acc = T.Zero;
    foreach (var x in xs) acc += x;
    return acc;
}
Fix64 total = Sum<Fix64>([Fix64.One, (Fix64)2, (Fix64)3]);
```

Casts to/from `float` and `double` are explicit on purpose — the difference between fixed and floating point matters as much as the difference between integer and float, and the type system shouldn't let you forget it.

## What's in the box

- **`Fix64`** — core Q31.32 type. Arithmetic, comparison, conversions. `FastMul`/`FastAdd` for hot paths that have proven they won't overflow; `MulChecked` when you need an exception on overflow instead of saturation.
- **`Fix64Wide`** — Q95.32 over `Int128`. Overflow-safe accumulator for dot products, magnitudes, and intermediate products that exceed `Fix64`'s range. Narrowing back to `Fix64` is checked + saturating.
- **`Fix64.Math.cs`** — `Min` / `Max` / `Clamp` / `Saturate` / `Lerp` / `InverseLerp` / `SmoothStep` / `Remap` / `Frac` / `Truncate` / `CopySign` / `ApproximatelyEqual` / `MoveTowards`, plus angle helpers (`NormalizeAngle`, `DeltaAngle`, `LerpAngle`, `MoveTowardsAngle`, `DegToRad`, `RadToDeg`, `SinCos`).
- **`Fix64.MathExt.cs`** — `E`, `Tau` constants; `Exp`, `Exp2`, `Pow10`, `Cbrt`, `Sech2`, `PowI`. Built directly on the internal `Pow2` primitive instead of re-deriving them through the general `Pow(b, exp)` path.
- **Trig** — `Sin`, `Cos`, `Tan`, `Asin`, `Acos`, `Atan`, `Atan2`. `Sin`/`Cos` are LUT-backed; `FastSin`/`FastCos` skip the linear interpolation step.
- **Power / log** — `Pow`, `Sqrt`, `Ln`, `Log2`. (Also internal `Pow2`, exposed publicly via `Exp2`.)
- **`Fix64.GenericMath.cs`** — full `INumber<Fix64>`, `ISignedNumber<Fix64>`, `IMinMaxValue<Fix64>` so `Fix64` plugs into generic-math algorithms (.NET 7+).
- **`Fix64.Formatting.cs`** — `Parse`, `TryParse`, `ToString`, `ISpanFormattable`, `IUtf8SpanFormattable` with culture-aware format providers.
- **`Fix64Vec2` / `Fix64Vec3` / `Fix64Vec4`** — vector types with overflow-safe `Wide` variants for dot/length/distance.
- **`Fix64Quaternion`** — `Slerp`, `Nlerp`, `FromEuler`, `LookRotation`, `Angle`, `RotateTowards`.
- **`Fix64Transform3D`** — rigid-plus-scale transform (origin + rotation + per-axis scale), modelled after Godot's `Transform3D`.

## Determinism

The guarantee:

- **All operations are pure integer arithmetic.** No `double`/`float` in any computation path. Multiplication uses `Math.BigMul` (a deterministic 64×64 → 128 intrinsic), division uses long-division on the raw integer, trig is LUT-driven. Bit-identical results follow from the integer ISA — same on x64, ARM64, RISC-V, NativeAOT, CoreCLR, Mono.
- **Golden-checksum regression tests.** `DeterminismTests.cs` locks in the exact bit pattern produced by three fixed input sequences (`Pr1_/Pr2_/Pr3_FixedInputSequence_ProducesGoldenChecksum`). Any change that perturbs the output fails the test.
- **AOT-compatible.** `IsAotCompatible: true`. No reflection, no runtime code generation.

What this *does not* cover:

- Float conversions (`(double)x`, `(Fix64)1.5`) are themselves deterministic, but the moment you do *anything* with the resulting `double` (further math, `Math.Sin`, comparisons), you're back in non-deterministic territory. Stay in `Fix64` for branch-driving math; cross the float boundary only at display/render time.
- `Pow(b, exp)` for arbitrary inputs is deterministic but not arbitrarily precise — accuracy floor is ~5 decimal digits in the worst case. Use `PowI` for integer exponents and `Sqrt` / `Cbrt` for the obvious special cases when precision matters.

## Building

Requires the **.NET 10 SDK** (`LangVersion: latest`, C# 14).

```bash
dotnet build src/BetterFixedMath.csproj   -c Release
dotnet test  tests/BetterFixedMath.Tests.csproj -c Release
```

Project flags: `IsAotCompatible: true`, `Deterministic: true`, `TreatWarningsAsErrors: true`. A clean build emits zero warnings.

The test project pulls in `MemoryPack` to verify `Fix64`'s raw-Int64 layout serializes round-trip-cleanly with zero-copy binary serializers; the library itself has no NuGet dependencies.

## Origins

Started life as a port of [libfixmath](https://code.google.com/archive/p/libfixmath/) (Apache 2.0). The original C# port was by André Slupik (see `LICENSE.txt`); subsequent work added the vector / quaternion / transform types, the `INumber<T>` generic-math interfaces, the `Fix64Wide` accumulator, the `Fix64.MathExt` primitive set, and the determinism test harness.

## License

Apache License 2.0 — see `LICENSE.txt`.
