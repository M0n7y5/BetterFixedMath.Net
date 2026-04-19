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

        // 10. Fix64Vec3 — construction, arithmetic, dot, cross, normalize (narrow and wide)
        var v3a = new Fix64Vec3((Fix64)1, (Fix64)2, (Fix64)3);
        var v3b = new Fix64Vec3((Fix64)4, (Fix64)5, (Fix64)6);
        checksum += (v3a + v3b).X.RawValue;
        checksum += (v3a * v3b).Z.RawValue;
        checksum += Fix64Vec3.Dot(v3a, v3b).RawValue;
        checksum += Fix64Vec3.Cross(v3a, v3b).Y.RawValue;
        checksum += ((Fix64)v3a.LengthSquaredWide()).RawValue;
        checksum += v3a.LengthWide().RawValue;
        checksum += v3a.Normalize().X.RawValue;

        // 10b. Fix64Vec2 + Fix64Vec4
        var v2a = new Fix64Vec2((Fix64)3, (Fix64)4);
        checksum += v2a.Length().RawValue;
        checksum += Fix64Vec2.Dot(v2a, new Fix64Vec2((Fix64)1, (Fix64)1)).RawValue;
        var v4a = new Fix64Vec4((Fix64)1, (Fix64)2, (Fix64)2, (Fix64)0);
        checksum += v4a.LengthSquared().RawValue;

        // 11. Fix64Quaternion — construction, multiplication, rotation, slerp, euler
        var qa = Fix64Quaternion.FromAxisAngle(Fix64Vec3.UnitY, Fix64.PiOver2);
        var qb = Fix64Quaternion.FromAxisAngle(Fix64Vec3.UnitZ, (Fix64)0.5m);
        checksum += (qa * qb).W.RawValue;
        checksum += qa.Rotate(Fix64Vec3.UnitX).Z.RawValue;
        checksum += Fix64Quaternion.Slerp(qa, qb, (Fix64)0.5m).X.RawValue;
        checksum += Fix64Quaternion.Nlerp(qa, qb, (Fix64)0.5m).Y.RawValue;
        checksum += Fix64Quaternion.FromEuler((Fix64)0.3m, (Fix64)0.5m, (Fix64)0.2m).X.RawValue;
        checksum += qa.ToEuler().X.RawValue;
        checksum += Fix64Quaternion.LookRotation(Fix64Vec3.UnitX, Fix64Vec3.UnitY).W.RawValue;
        checksum += Fix64Quaternion.Angle(qa, qb).RawValue;
        checksum += Fix64Quaternion.RotateTowards(qa, qb, (Fix64)0.1m).X.RawValue;

        // 12. Fix64Transform3D — compose + transform-point + inverse
        var tA = new Fix64Transform3D(new Fix64Vec3((Fix64)1, (Fix64)0, (Fix64)0), qa, Fix64Vec3.One);
        var tB = Fix64Transform3D.FromPosition(new Fix64Vec3((Fix64)2, (Fix64)3, (Fix64)4));
        var tComposed = tA * tB;
        checksum += tComposed.Origin.X.RawValue;
        var txp = tA.TransformPoint(new Fix64Vec3((Fix64)5, (Fix64)6, (Fix64)7));
        checksum += txp.Y.RawValue;
        var td = tA.TransformDirection(Fix64Vec3.UnitZ);
        checksum += td.Z.RawValue;
        var invP = tA.InverseTransformPoint(txp);
        checksum += invP.X.RawValue;
        checksum += tA.Inverse().Origin.Z.RawValue;
        checksum += tA.AffineInverse().Origin.Y.RawValue;
        checksum += tA.Orthonormalized().Rotation.X.RawValue;
        checksum += Fix64Transform3D.LookingAt(Fix64Vec3.Zero, new Fix64Vec3((Fix64)1, (Fix64)0, (Fix64)0), Fix64Vec3.UnitY).Rotation.W.RawValue;
        checksum += Fix64Transform3D.Lerp(Fix64Transform3D.Identity, tA, (Fix64)0.5m).Origin.X.RawValue;

        // 13. System.Numerics interop
        var sysV3 = (System.Numerics.Vector3)v3a;
        var backV3 = (Fix64Vec3)sysV3;
        checksum += backV3.X.RawValue;
        var sysQ = (System.Numerics.Quaternion)qa;
        var backQ = (Fix64Quaternion)sysQ;
        checksum += backQ.W.RawValue;
        var sysM = tA.ToSystemMatrix();
        var backT = Fix64Transform3D.FromSystemMatrix(sysM);
        checksum += backT.Origin.X.RawValue;

        // 14. Fix64Wide operator surface + narrowing + Sqrt
        Fix64Wide w1 = (Fix64)3; Fix64Wide w2 = (Fix64)4;
        Fix64Wide wsum = w1 + w2;
        Fix64Wide wmul = w1 * w2;
        Fix64Wide wneg = -w1;
        checksum += (long)((Fix64)wsum).RawValue;
        checksum += (long)((Fix64)wmul).RawValue;
        checksum += (long)((Fix64)wneg).RawValue;
        Fix64 wsqrt = Fix64Wide.Sqrt((Fix64Wide)(Fix64)25);   // 5
        checksum += wsqrt.RawValue;
        Fix64 satLow = Fix64Wide.FromRaw((Int128)long.MinValue - 1000).ToFix64Saturating();
        checksum += satLow.RawValue;

        Console.WriteLine($"AOT smoke completed. Checksum={checksum}");
        return 0;
    }

    private static T GenericAdd<T>(T x, T y) where T : INumber<T> => x + y;
}
