// submodules/BetterFixedMath.Net/tools/AotSmoke/Program.cs
using System;
using System.Globalization;
using System.Numerics;
using MemoryPack;
using MemoryPack.Formatters;

namespace BetterFixedMath.AotSmoke;

internal static class Program
{
    private static int Main()
    {
        // Register Fix64 with MemoryPack as an unmanaged-type formatter.
        // Fix64 is a readonly struct { long _rawValue } — fully blittable.
        // The parameterless Register<T>() requires IMemoryPackFormatterRegister; use
        // the formatter-instance overload with UnmanagedFormatter<T> instead.
        MemoryPackFormatterProvider.Register(new UnmanagedFormatter<Fix64>());
        MemoryPackFormatterProvider.Register(new UnmanagedArrayFormatter<Fix64>());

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

        // 9. MemoryPack roundtrip
        var bytes = MemoryPackSerializer.Serialize(a);
        var deserialized = MemoryPackSerializer.Deserialize<Fix64>(bytes);
        checksum += deserialized.RawValue;
        var arr = new[] { a, b, Fix64.One, Fix64.Zero };
        var arrBytes = MemoryPackSerializer.Serialize(arr);
        var arrDeserialized = MemoryPackSerializer.Deserialize<Fix64[]>(arrBytes)!;
        checksum += arrDeserialized.Length;

        Console.WriteLine($"AOT smoke completed. Checksum={checksum}");
        return 0;
    }

    private static T GenericAdd<T>(T x, T y) where T : INumber<T> => x + y;
}
