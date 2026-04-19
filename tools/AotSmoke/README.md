# BetterFixedMath AOT Smoke Test

Standalone Native AOT publish gate for the `BetterFixedMath` library. Exercises
every public `Fix64` surface (operators, conversions, math helpers, generic-math
dispatch, formatting, parsing, blittable array roundtrip) and validates that:

1. `dotnet publish -p:PublishAot=true` produces zero AOT/trim warnings (enforced
   by `TreatWarningsAsErrors=true` in the csproj).
2. The published native binary runs to completion and exits 0.

## Run the gate

```bash
cd submodules/BetterFixedMath.Net
dotnet publish tools/AotSmoke/BetterFixedMath.AotSmoke.csproj -r linux-x64 -c Release
./tools/AotSmoke/bin/Release/net10.0/linux-x64/publish/BetterFixedMath.AotSmoke
```

Expected:

- Publish succeeds with no warnings.
- Binary prints `AOT smoke completed. Checksum=<value>` and exits 0.

## What this proves

- `Fix64` and its surface are AOT-safe: no reflection, no dynamic codegen, no
  unbounded generics, no `[RequiresDynamicCode]`/`[RequiresUnreferencedCode]`
  transitively reachable.
- Generic-math dispatch (`where T : INumber<T>`) inlines correctly and produces
  no warnings under AOT — the JIT + ILC path fully devirtualize it.
- `Fix64` is blittable (`readonly struct { long _rawValue }`), so `Fix64[]` can
  round-trip as raw bytes via `MemoryMarshal.AsBytes` / `MemoryMarshal.Cast` —
  demonstrated in section 9 of `Program.cs`.

### Phase 3 coverage

Sections 10-14 additionally verify:

- `Fix64Vec2/3/4` — arithmetic, dot, cross, narrow and wide magnitude paths, normalize are all AOT-clean.
- `Fix64Quaternion` — including `Slerp` (with `Fix64.Acos` + `Fix64.Sin`), `FromEuler`/`ToEuler`, `LookRotation`, `Angle`, `RotateTowards`.
- `Fix64Transform3D` — compose (`*`), `TransformPoint`/`Direction`, inverse paths, `LookingAt`, `Lerp`, and `Matrix4x4` interop via `Matrix4x4.Decompose` / `CreateFromQuaternion`.
- `System.Numerics` conversions — round-trip lossy but AOT-safe.
- `Fix64Wide` — Int128-backed Q95.32 accumulator, operator surface, narrowing (checked + saturating), and Sqrt.

## Known gap: MemoryPack

The initial plan called for `MemoryPackSerializer.Serialize<Fix64>` / `Deserialize`
roundtrips as part of this gate. That path is **not yet AOT-clean** in MemoryPack
1.21.4 (the current NuGet release): `MemoryPackFormatterProvider.Cache<T>` and
`TypeHelpers.Cache<T>` static constructors invoke `MakeGenericMethod` and
`MethodInfo.Invoke`, which the NativeAOT ILC flags as IL2104 + IL3053 on
every call site regardless of whether the user supplies a custom formatter or
marks the type `[MemoryPackable]`. This is a library-level limitation and not
something user code can work around.

Downstream code that needs MemoryPack serialization of `Fix64` at AOT should
either pin to a future MemoryPack release with full AOT annotations, fork
MemoryPack.Core with the reflection paths trimmed, or substitute an
AOT-clean serializer (e.g. `System.Text.Json` with source gen, or hand-rolled
`MemoryMarshal`-based serialization for blittable types like `Fix64`).

## Scope

Linux-x64 only. The library itself is architecture-independent, so adding
cross-platform publishes (`win-x64`, `osx-arm64`) is mechanical — re-run the
publish command with the respective `-r` argument when needed.

## Updating

When adding new public `Fix64` surface (new methods, new helpers, new interfaces,
new operators), add a corresponding call in `Program.cs` so the AOT gate
continues to cover the full surface.
