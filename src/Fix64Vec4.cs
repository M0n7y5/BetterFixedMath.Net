// submodules/BetterFixedMath.Net/src/Fix64Vec4.cs
using System;
using System.Globalization;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace BetterFixedMath;

[StructLayout(LayoutKind.Sequential)]
public readonly partial struct Fix64Vec4
    : IEquatable<Fix64Vec4>, ISpanFormattable, IUtf8SpanFormattable
{
    public readonly Fix64 X;
    public readonly Fix64 Y;
    public readonly Fix64 Z;
    public readonly Fix64 W;

    public static readonly Fix64Vec4 Zero  = new(Fix64.Zero, Fix64.Zero, Fix64.Zero, Fix64.Zero);
    public static readonly Fix64Vec4 One   = new(Fix64.One,  Fix64.One,  Fix64.One,  Fix64.One);
    public static readonly Fix64Vec4 UnitX = new(Fix64.One,  Fix64.Zero, Fix64.Zero, Fix64.Zero);
    public static readonly Fix64Vec4 UnitY = new(Fix64.Zero, Fix64.One,  Fix64.Zero, Fix64.Zero);
    public static readonly Fix64Vec4 UnitZ = new(Fix64.Zero, Fix64.Zero, Fix64.One,  Fix64.Zero);
    public static readonly Fix64Vec4 UnitW = new(Fix64.Zero, Fix64.Zero, Fix64.Zero, Fix64.One);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Fix64Vec4(Fix64 x, Fix64 y, Fix64 z, Fix64 w) { X = x; Y = y; Z = z; W = w; }
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Fix64Vec4(Fix64 splat) { X = splat; Y = splat; Z = splat; W = splat; }
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Fix64Vec4(Fix64Vec3 xyz, Fix64 w) { X = xyz.X; Y = xyz.Y; Z = xyz.Z; W = w; }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Fix64Vec4 operator +(Fix64Vec4 a, Fix64Vec4 b) => new(a.X + b.X, a.Y + b.Y, a.Z + b.Z, a.W + b.W);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Fix64Vec4 operator -(Fix64Vec4 a, Fix64Vec4 b) => new(a.X - b.X, a.Y - b.Y, a.Z - b.Z, a.W - b.W);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Fix64Vec4 operator *(Fix64Vec4 a, Fix64Vec4 b) => new(a.X * b.X, a.Y * b.Y, a.Z * b.Z, a.W * b.W);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Fix64Vec4 operator *(Fix64Vec4 v, Fix64 s) => new(v.X * s, v.Y * s, v.Z * s, v.W * s);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Fix64Vec4 operator *(Fix64 s, Fix64Vec4 v) => new(v.X * s, v.Y * s, v.Z * s, v.W * s);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Fix64Vec4 operator /(Fix64Vec4 a, Fix64Vec4 b) => new(a.X / b.X, a.Y / b.Y, a.Z / b.Z, a.W / b.W);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Fix64Vec4 operator /(Fix64Vec4 v, Fix64 s) => new(v.X / s, v.Y / s, v.Z / s, v.W / s);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Fix64Vec4 operator -(Fix64Vec4 v) => new(-v.X, -v.Y, -v.Z, -v.W);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator ==(Fix64Vec4 a, Fix64Vec4 b) => a.X == b.X && a.Y == b.Y && a.Z == b.Z && a.W == b.W;
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator !=(Fix64Vec4 a, Fix64Vec4 b) => !(a == b);

    // --- Magnitude (narrow — throws on overflow) ---
    public Fix64 LengthSquared() => Fix64.MulChecked(X, X) + Fix64.MulChecked(Y, Y) + Fix64.MulChecked(Z, Z) + Fix64.MulChecked(W, W);
    public Fix64 Length() => Fix64.Sqrt(LengthSquared());

    public Fix64Wide LengthSquaredWide()
    {
        Fix64Wide wx = X, wy = Y, wz = Z, ww = W;
        return wx * wx + wy * wy + wz * wz + ww * ww;
    }
    public Fix64 LengthWide() => Fix64Wide.Sqrt(LengthSquaredWide());

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Fix64 Dot(Fix64Vec4 a, Fix64Vec4 b) => a.X * b.X + a.Y * b.Y + a.Z * b.Z + a.W * b.W;
    public static Fix64Wide DotWide(Fix64Vec4 a, Fix64Vec4 b)
    {
        Fix64Wide ax = a.X, ay = a.Y, az = a.Z, aw = a.W, bx = b.X, by = b.Y, bz = b.Z, bw = b.W;
        return ax * bx + ay * by + az * bz + aw * bw;
    }

    public Fix64 DistanceSquared(Fix64Vec4 other) => (this - other).LengthSquared();
    public Fix64Wide DistanceSquaredWide(Fix64Vec4 other) => (this - other).LengthSquaredWide();
    public Fix64 Distance(Fix64Vec4 other) => (this - other).Length();
    public Fix64 DistanceWide(Fix64Vec4 other) => (this - other).LengthWide();

    public Fix64Vec4 Normalize()
    {
        Fix64 len = LengthWide();
        if (len == Fix64.Zero) throw new DivideByZeroException("Cannot normalize a zero-length vector.");
        return new(X / len, Y / len, Z / len, W / len);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Fix64Vec4 Min(Fix64Vec4 a, Fix64Vec4 b)
        => new(Fix64.Min(a.X, b.X), Fix64.Min(a.Y, b.Y), Fix64.Min(a.Z, b.Z), Fix64.Min(a.W, b.W));
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Fix64Vec4 Max(Fix64Vec4 a, Fix64Vec4 b)
        => new(Fix64.Max(a.X, b.X), Fix64.Max(a.Y, b.Y), Fix64.Max(a.Z, b.Z), Fix64.Max(a.W, b.W));
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Fix64Vec4 Clamp(Fix64Vec4 v, Fix64Vec4 min, Fix64Vec4 max) => Min(Max(v, min), max);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Fix64Vec4 Lerp(Fix64Vec4 a, Fix64Vec4 b, Fix64 t) => a + (b - a) * t;
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Fix64Vec4 Abs() => new(Fix64.Abs(X), Fix64.Abs(Y), Fix64.Abs(Z), Fix64.Abs(W));
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Fix64Vec4 Negate() => -this;

    public static explicit operator Vector4(Fix64Vec4 v) => new((float)v.X, (float)v.Y, (float)v.Z, (float)v.W);
    public static explicit operator Fix64Vec4(Vector4 v)
    {
        if (!float.IsFinite(v.X) || !float.IsFinite(v.Y) || !float.IsFinite(v.Z) || !float.IsFinite(v.W))
            throw new ArgumentException("Cannot convert non-finite Vector4 to Fix64Vec4.", nameof(v));
        return new((Fix64)v.X, (Fix64)v.Y, (Fix64)v.Z, (Fix64)v.W);
    }

    public bool Equals(Fix64Vec4 other) => X == other.X && Y == other.Y && Z == other.Z && W == other.W;
    public override bool Equals(object? obj) => obj is Fix64Vec4 other && Equals(other);
    public override int GetHashCode() => HashCode.Combine(X.RawValue, Y.RawValue, Z.RawValue, W.RawValue);

    public override string ToString() => ToString("G", CultureInfo.InvariantCulture);
    public string ToString(string? format, IFormatProvider? provider)
        => $"<{X.ToString(format, provider)}, {Y.ToString(format, provider)}, {Z.ToString(format, provider)}, {W.ToString(format, provider)}>";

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
