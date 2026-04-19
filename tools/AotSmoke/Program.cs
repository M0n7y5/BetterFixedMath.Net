// submodules/BetterFixedMath.Net/tools/AotSmoke/Program.cs
using System;
using System.Globalization;
using System.Numerics;
using System.Runtime.InteropServices;

namespace BetterFixedMath.AotSmoke;

internal static class Program
{
    private static int Main()
    {
        long checksum = 0;

        // 1. Arithmetic operators
        var a = (Fix64)3.14m;
        var b = (Fix64)2.71m;
        checksum += (a + b).RawValue;
        checksum += (a - b).RawValue;
        checksum += (a * b).RawValue;
        checksum += (a / b).RawValue;
        checksum += (a % b).RawValue;
        checksum += (-a).RawValue;
        checksum += (+a).RawValue;
        checksum += (++a).RawValue;
        checksum += (--a).RawValue;

        // 2. Comparison operators
        if (a == b) checksum++;
        if (a != b) checksum++;
        if (a > b) checksum++;
        if (a < b) checksum++;
        if (a >= b) checksum++;
        if (a <= b) checksum++;

        // 3. Conversions
        checksum += ((Fix64)42).RawValue;
        checksum += ((Fix64)42L).RawValue;
        checksum += ((Fix64)42f).RawValue;
        checksum += ((Fix64)42.0).RawValue;
        checksum += ((Fix64)42m).RawValue;
        checksum += (long)a;
        checksum += (long)(float)a;
        checksum += (long)(double)a;
        checksum += (long)(decimal)a;

        // 4. Static math
        checksum += Fix64.Abs(a).RawValue;
        checksum += Fix64.FastAbs(a).RawValue;
        checksum += Fix64.Sign(a);
        checksum += Fix64.Floor(a).RawValue;
        checksum += Fix64.Ceiling(a).RawValue;
        checksum += Fix64.Round(a).RawValue;
        checksum += Fix64.Sqrt(Fix64.Abs(a)).RawValue;
        checksum += Fix64.Pow(a, b).RawValue;
        checksum += Fix64.Sin(a).RawValue;
        checksum += Fix64.Cos(a).RawValue;
        checksum += Fix64.Tan((Fix64)0.5m).RawValue;
        checksum += Fix64.Atan(a).RawValue;
        checksum += Fix64.Atan2(a, b).RawValue;

        // 5. Helpers from Fix64.Math.cs
        checksum += Fix64.Min(a, b).RawValue;
        checksum += Fix64.Max(a, b).RawValue;
        checksum += Fix64.Clamp(a, -Fix64.One, Fix64.One).RawValue;
        checksum += Fix64.Saturate(a).RawValue;
        checksum += Fix64.Lerp(a, b, (Fix64)0.5m).RawValue;
        checksum += Fix64.SmoothStep(Fix64.Zero, Fix64.One, (Fix64)0.5m).RawValue;
        checksum += Fix64.Frac(a).RawValue;
        checksum += Fix64.Truncate(a).RawValue;
        checksum += Fix64.CopySign(a, -b).RawValue;

        // 6. Generic-math dispatch
        checksum += GenericAdd(a, b).RawValue;

        // 7. Formatting (UTF-16)
        var s = a.ToString("G", CultureInfo.InvariantCulture);
        checksum += s.Length;
        Span<char> charBuf = stackalloc char[64];
        if (a.TryFormat(charBuf, out int charsWritten, "G", CultureInfo.InvariantCulture))
        {
            checksum += charsWritten;
        }

        // 7b. Formatting (UTF-8)
        Span<byte> byteBuf = stackalloc byte[64];
        if (a.TryFormat(byteBuf, out int bytesWritten, "G", CultureInfo.InvariantCulture))
        {
            checksum += bytesWritten;
        }

        // 8. Parsing
        var parsed = Fix64.Parse("3.14", NumberStyles.Number, CultureInfo.InvariantCulture);
        checksum += parsed.RawValue;
        if (Fix64.TryParse("2.71", NumberStyles.Number, CultureInfo.InvariantCulture, out var tp))
        {
            checksum += tp.RawValue;
        }

        // 9. Blittable roundtrip via MemoryMarshal (AOT-clean replacement for MemoryPack).
        //
        // MemoryPack.Core 1.21.4 (net8.0 NuGet) cannot be used with
        // PublishAot=true + TreatWarningsAsErrors=true: its internal
        // TypeHelpers.Cache<T> and MemoryPackFormatterProvider.Cache<T> static
        // constructors use MakeGenericMethod / Activator.CreateInstance, which the
        // NativeAOT ILC flags as IL2104 + IL3053 even for [MemoryPackable] wrapper
        // types.  This is a library-level issue present for every caller — not
        // something fixable by custom formatters or source-generator wrappers in
        // user code.
        //
        // Downstream production code that actually needs MemoryPack serialization
        // should pin MemoryPack to a version that ships full AOT annotations, or
        // use a dedicated AOT-safe serializer (e.g. System.Text.Json with source
        // generation, or MemoryPack with a forked/patched Core assembly).
        //
        // For this gate we demonstrate Fix64 is blittable end-to-end using
        // MemoryMarshal.AsBytes, which is a zero-allocation, zero-reflection
        // path that is fully AOT-safe.
        var arr = new Fix64[] { a, b, Fix64.One, Fix64.Zero };
        // Serialize: view the Fix64[] as a raw byte span and copy it out.
        Span<byte> serialized = stackalloc byte[arr.Length * 8]; // Fix64 = 8 bytes
        MemoryMarshal.AsBytes(arr.AsSpan()).CopyTo(serialized);
        // Deserialize: reinterpret the raw bytes back into a Fix64[].
        var roundtripped = MemoryMarshal.Cast<byte, Fix64>(serialized).ToArray();
        checksum += roundtripped.Length;
        for (int i = 0; i < arr.Length; i++)
        {
            if (arr[i] != roundtripped[i])
                throw new InvalidOperationException($"MemoryMarshal roundtrip mismatch at [{i}]");
        }
        // Single-value roundtrip via RawValue (blittable long).
        var singleBytes = BitConverter.GetBytes(a.RawValue);
        var singleBack = Fix64.FromRaw(BitConverter.ToInt64(singleBytes));
        checksum += singleBack.RawValue;

        Console.WriteLine($"AOT smoke completed. Checksum={checksum}");
        return 0;
    }

    private static T GenericAdd<T>(T x, T y) where T : INumber<T> => x + y;
}
