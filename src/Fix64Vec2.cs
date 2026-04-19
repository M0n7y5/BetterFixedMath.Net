// submodules/BetterFixedMath.Net/src/Fix64Vec2.cs
using System;
using System.Globalization;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace BetterFixedMath;

[StructLayout(LayoutKind.Sequential)]
public readonly partial struct Fix64Vec2
    : IEquatable<Fix64Vec2>, ISpanFormattable, IUtf8SpanFormattable
{
    public readonly Fix64 X;
    public readonly Fix64 Y;

    public static readonly Fix64Vec2 Zero  = new(Fix64.Zero, Fix64.Zero);
    public static readonly Fix64Vec2 One   = new(Fix64.One,  Fix64.One);
    public static readonly Fix64Vec2 UnitX = new(Fix64.One,  Fix64.Zero);
    public static readonly Fix64Vec2 UnitY = new(Fix64.Zero, Fix64.One);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Fix64Vec2(Fix64 x, Fix64 y) { X = x; Y = y; }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Fix64Vec2(Fix64 splat) { X = splat; Y = splat; }

    // --- Operators ---
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Fix64Vec2 operator +(Fix64Vec2 a, Fix64Vec2 b) => new(a.X + b.X, a.Y + b.Y);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Fix64Vec2 operator -(Fix64Vec2 a, Fix64Vec2 b) => new(a.X - b.X, a.Y - b.Y);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Fix64Vec2 operator *(Fix64Vec2 a, Fix64Vec2 b) => new(a.X * b.X, a.Y * b.Y);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Fix64Vec2 operator *(Fix64Vec2 v, Fix64 s) => new(v.X * s, v.Y * s);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Fix64Vec2 operator *(Fix64 s, Fix64Vec2 v) => new(v.X * s, v.Y * s);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Fix64Vec2 operator /(Fix64Vec2 a, Fix64Vec2 b) => new(a.X / b.X, a.Y / b.Y);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Fix64Vec2 operator /(Fix64Vec2 v, Fix64 s) => new(v.X / s, v.Y / s);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Fix64Vec2 operator -(Fix64Vec2 v) => new(-v.X, -v.Y);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator ==(Fix64Vec2 a, Fix64Vec2 b) => a.X == b.X && a.Y == b.Y;
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator !=(Fix64Vec2 a, Fix64Vec2 b) => !(a == b);

    // --- Magnitude (narrow — throws OverflowException if components are too large) ---
    /// <summary>
    /// Computes X*X + Y*Y. Throws <see cref="OverflowException"/> if any component² exceeds
    /// Fix64 range (components above ~46340 overflow). Use <see cref="LengthSquaredWide"/> for
    /// large-magnitude vectors (e.g. arena positions in the 30–60 km range).
    /// </summary>
    public Fix64 LengthSquared() => MulChecked(X, X) + MulChecked(Y, Y);
    public Fix64 Length() => Fix64.Sqrt(LengthSquared());

    /// <summary>
    /// Multiplies two Fix64 values and throws <see cref="OverflowException"/> if the result
    /// overflows Fix64 range (instead of saturating like the normal operator).
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static Fix64 MulChecked(Fix64 x, Fix64 y)
    {
        const int NUM_BITS = 64;
        const int FRACTIONAL_PLACES = 32;
        long xl = x.RawValue;
        long yl = y.RawValue;
        long hi = Math.BigMul(xl, yl, out long lo);
        long result = (hi << (NUM_BITS - FRACTIONAL_PLACES)) | (long)((ulong)lo >> FRACTIONAL_PLACES);
        long expectedHighOfHi = result >> (NUM_BITS - 1);
        long actualHighOfHi = hi >> (FRACTIONAL_PLACES - 1);
        if (actualHighOfHi != expectedHighOfHi)
            throw new OverflowException("Fix64 multiplication overflow in LengthSquared.");
        return Fix64.FromRaw(result);
    }

    // --- Magnitude (wide — never overflow) ---
    public Fix64Wide LengthSquaredWide()
    {
        Fix64Wide wx = X; Fix64Wide wy = Y;
        return wx * wx + wy * wy;
    }
    public Fix64 LengthWide() => Fix64Wide.Sqrt(LengthSquaredWide());

    // --- Dot / Distance (two-tier) ---
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Fix64 Dot(Fix64Vec2 a, Fix64Vec2 b) => a.X * b.X + a.Y * b.Y;

    public static Fix64Wide DotWide(Fix64Vec2 a, Fix64Vec2 b)
    {
        Fix64Wide ax = a.X, ay = a.Y, bx = b.X, by = b.Y;
        return ax * bx + ay * by;
    }

    public Fix64 DistanceSquared(Fix64Vec2 other) => (this - other).LengthSquared();
    public Fix64Wide DistanceSquaredWide(Fix64Vec2 other) => (this - other).LengthSquaredWide();
    public Fix64 Distance(Fix64Vec2 other) => (this - other).Length();
    public Fix64 DistanceWide(Fix64Vec2 other) => (this - other).LengthWide();

    public Fix64Vec2 Normalize()
    {
        Fix64 len = LengthWide();
        if (len == Fix64.Zero) throw new DivideByZeroException("Cannot normalize a zero-length vector.");
        return new(X / len, Y / len);
    }

    // --- Helpers ---
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Fix64Vec2 Min(Fix64Vec2 a, Fix64Vec2 b) => new(Fix64.Min(a.X, b.X), Fix64.Min(a.Y, b.Y));
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Fix64Vec2 Max(Fix64Vec2 a, Fix64Vec2 b) => new(Fix64.Max(a.X, b.X), Fix64.Max(a.Y, b.Y));
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Fix64Vec2 Clamp(Fix64Vec2 v, Fix64Vec2 min, Fix64Vec2 max) => Min(Max(v, min), max);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Fix64Vec2 Lerp(Fix64Vec2 a, Fix64Vec2 b, Fix64 t) => a + (b - a) * t;
    public static Fix64Vec2 Reflect(Fix64Vec2 v, Fix64Vec2 normal) => v - normal * (Dot(v, normal) * (Fix64)2);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Fix64Vec2 Abs() => new(Fix64.Abs(X), Fix64.Abs(Y));
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Fix64Vec2 Negate() => -this;

    // --- System.Numerics interop ---
    public static explicit operator Vector2(Fix64Vec2 v) => new((float)v.X, (float)v.Y);
    public static explicit operator Fix64Vec2(Vector2 v)
    {
        if (!float.IsFinite(v.X) || !float.IsFinite(v.Y))
            throw new ArgumentException("Cannot convert non-finite Vector2 to Fix64Vec2.", nameof(v));
        return new((Fix64)v.X, (Fix64)v.Y);
    }

    // --- Equality + hashing ---
    public bool Equals(Fix64Vec2 other) => X == other.X && Y == other.Y;
    public override bool Equals(object? obj) => obj is Fix64Vec2 other && Equals(other);
    public override int GetHashCode() => HashCode.Combine(X.RawValue, Y.RawValue);

    // --- Formatting ---
    public override string ToString() => ToString("G", CultureInfo.InvariantCulture);

    public string ToString(string? format, IFormatProvider? provider)
        => $"<{X.ToString(format, provider)}, {Y.ToString(format, provider)}>";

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
