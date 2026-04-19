// submodules/BetterFixedMath.Net/src/Fix64Vec3.cs
using System;
using System.Globalization;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace BetterFixedMath;

[StructLayout(LayoutKind.Sequential)]
public readonly partial struct Fix64Vec3
    : IEquatable<Fix64Vec3>, ISpanFormattable, IUtf8SpanFormattable
{
    public readonly Fix64 X;
    public readonly Fix64 Y;
    public readonly Fix64 Z;

    public static readonly Fix64Vec3 Zero  = new(Fix64.Zero, Fix64.Zero, Fix64.Zero);
    public static readonly Fix64Vec3 One   = new(Fix64.One,  Fix64.One,  Fix64.One);
    public static readonly Fix64Vec3 UnitX = new(Fix64.One,  Fix64.Zero, Fix64.Zero);
    public static readonly Fix64Vec3 UnitY = new(Fix64.Zero, Fix64.One,  Fix64.Zero);
    public static readonly Fix64Vec3 UnitZ = new(Fix64.Zero, Fix64.Zero, Fix64.One);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Fix64Vec3(Fix64 x, Fix64 y, Fix64 z) { X = x; Y = y; Z = z; }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Fix64Vec3(Fix64 splat) { X = splat; Y = splat; Z = splat; }

    // --- Operators ---
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Fix64Vec3 operator +(Fix64Vec3 a, Fix64Vec3 b) => new(a.X + b.X, a.Y + b.Y, a.Z + b.Z);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Fix64Vec3 operator -(Fix64Vec3 a, Fix64Vec3 b) => new(a.X - b.X, a.Y - b.Y, a.Z - b.Z);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Fix64Vec3 operator *(Fix64Vec3 a, Fix64Vec3 b) => new(a.X * b.X, a.Y * b.Y, a.Z * b.Z);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Fix64Vec3 operator *(Fix64Vec3 v, Fix64 s) => new(v.X * s, v.Y * s, v.Z * s);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Fix64Vec3 operator *(Fix64 s, Fix64Vec3 v) => new(v.X * s, v.Y * s, v.Z * s);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Fix64Vec3 operator /(Fix64Vec3 a, Fix64Vec3 b) => new(a.X / b.X, a.Y / b.Y, a.Z / b.Z);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Fix64Vec3 operator /(Fix64Vec3 v, Fix64 s) => new(v.X / s, v.Y / s, v.Z / s);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Fix64Vec3 operator -(Fix64Vec3 v) => new(-v.X, -v.Y, -v.Z);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator ==(Fix64Vec3 a, Fix64Vec3 b) => a.X == b.X && a.Y == b.Y && a.Z == b.Z;
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator !=(Fix64Vec3 a, Fix64Vec3 b) => !(a == b);

    // --- Magnitude (narrow — throws on overflow) ---
    public Fix64 LengthSquared() => Fix64.MulChecked(X, X) + Fix64.MulChecked(Y, Y) + Fix64.MulChecked(Z, Z);
    public Fix64 Length() => Fix64.Sqrt(LengthSquared());

    // --- Magnitude (wide) ---
    public Fix64Wide LengthSquaredWide()
    {
        Fix64Wide wx = X, wy = Y, wz = Z;
        return wx * wx + wy * wy + wz * wz;
    }
    public Fix64 LengthWide() => Fix64Wide.Sqrt(LengthSquaredWide());

    // --- Dot / Distance ---
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Fix64 Dot(Fix64Vec3 a, Fix64Vec3 b) => a.X * b.X + a.Y * b.Y + a.Z * b.Z;

    public static Fix64Wide DotWide(Fix64Vec3 a, Fix64Vec3 b)
    {
        Fix64Wide ax = a.X, ay = a.Y, az = a.Z, bx = b.X, by = b.Y, bz = b.Z;
        return ax * bx + ay * by + az * bz;
    }

    public Fix64 DistanceSquared(Fix64Vec3 other) => (this - other).LengthSquared();
    public Fix64Wide DistanceSquaredWide(Fix64Vec3 other) => (this - other).LengthSquaredWide();
    public Fix64 Distance(Fix64Vec3 other) => (this - other).Length();
    public Fix64 DistanceWide(Fix64Vec3 other) => (this - other).LengthWide();

    public Fix64Vec3 Normalize()
    {
        Fix64 len = LengthWide();
        if (len == Fix64.Zero) throw new DivideByZeroException("Cannot normalize a zero-length vector.");
        return new(X / len, Y / len, Z / len);
    }

    // --- Cross product ---
    /// <summary>Right-handed cross: Cross(UnitX, UnitY) == UnitZ.</summary>
    public static Fix64Vec3 Cross(Fix64Vec3 a, Fix64Vec3 b) => new(
        a.Y * b.Z - a.Z * b.Y,
        a.Z * b.X - a.X * b.Z,
        a.X * b.Y - a.Y * b.X);

    // --- Helpers ---
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Fix64Vec3 Min(Fix64Vec3 a, Fix64Vec3 b) => new(Fix64.Min(a.X, b.X), Fix64.Min(a.Y, b.Y), Fix64.Min(a.Z, b.Z));
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Fix64Vec3 Max(Fix64Vec3 a, Fix64Vec3 b) => new(Fix64.Max(a.X, b.X), Fix64.Max(a.Y, b.Y), Fix64.Max(a.Z, b.Z));
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Fix64Vec3 Clamp(Fix64Vec3 v, Fix64Vec3 min, Fix64Vec3 max) => Min(Max(v, min), max);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Fix64Vec3 Lerp(Fix64Vec3 a, Fix64Vec3 b, Fix64 t) => a + (b - a) * t;
    public static Fix64Vec3 Reflect(Fix64Vec3 v, Fix64Vec3 normal) => v - normal * (Dot(v, normal) * (Fix64)2);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Fix64Vec3 Abs() => new(Fix64.Abs(X), Fix64.Abs(Y), Fix64.Abs(Z));
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Fix64Vec3 Negate() => -this;

    // --- Interop ---
    public static explicit operator Vector3(Fix64Vec3 v) => new((float)v.X, (float)v.Y, (float)v.Z);
    public static explicit operator Fix64Vec3(Vector3 v)
    {
        if (!float.IsFinite(v.X) || !float.IsFinite(v.Y) || !float.IsFinite(v.Z))
            throw new ArgumentException("Cannot convert non-finite Vector3 to Fix64Vec3.", nameof(v));
        return new((Fix64)v.X, (Fix64)v.Y, (Fix64)v.Z);
    }

    // --- Equality ---
    public bool Equals(Fix64Vec3 other) => X == other.X && Y == other.Y && Z == other.Z;
    public override bool Equals(object? obj) => obj is Fix64Vec3 other && Equals(other);
    public override int GetHashCode() => HashCode.Combine(X.RawValue, Y.RawValue, Z.RawValue);

    // --- Formatting ---
    public override string ToString() => ToString("G", CultureInfo.InvariantCulture);
    public string ToString(string? format, IFormatProvider? provider)
        => $"<{X.ToString(format, provider)}, {Y.ToString(format, provider)}, {Z.ToString(format, provider)}>";

    public bool TryFormat(Span<char> destination, out int charsWritten, ReadOnlySpan<char> format, IFormatProvider? provider)
    {
        var str = ToString(format.IsEmpty ? null : format.ToString(), provider);
        if (str.Length > destination.Length) { charsWritten = 0; return false; }
        str.AsSpan().CopyTo(destination);
        charsWritten = str.Length;
        return true;
    }

    public bool TryFormat(Span<byte> utf8Destination, out int bytesWritten, ReadOnlySpan<char> format, IFormatProvider? provider)
    {
        var str = ToString(format.IsEmpty ? null : format.ToString(), provider);
        var encoded = System.Text.Encoding.UTF8.GetBytes(str);
        if (encoded.Length > utf8Destination.Length) { bytesWritten = 0; return false; }
        encoded.CopyTo(utf8Destination);
        bytesWritten = encoded.Length;
        return true;
    }
}
