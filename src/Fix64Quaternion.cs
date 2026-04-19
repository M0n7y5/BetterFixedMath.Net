// submodules/BetterFixedMath.Net/src/Fix64Quaternion.cs
using System;
using System.Globalization;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace BetterFixedMath;

/// <summary>
/// Quaternion rotation in Fix64 space. XYZW storage order matches System.Numerics.Quaternion.
/// Identity is (0, 0, 0, 1).
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public readonly partial struct Fix64Quaternion
    : IEquatable<Fix64Quaternion>, ISpanFormattable, IUtf8SpanFormattable
{
    public readonly Fix64 X;
    public readonly Fix64 Y;
    public readonly Fix64 Z;
    public readonly Fix64 W;

    public static readonly Fix64Quaternion Identity = new(Fix64.Zero, Fix64.Zero, Fix64.Zero, Fix64.One);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Fix64Quaternion(Fix64 x, Fix64 y, Fix64 z, Fix64 w) { X = x; Y = y; Z = z; W = w; }

    /// <summary>
    /// Create a quaternion from an axis (must be unit-length) and an angle in radians.
    /// </summary>
    public static Fix64Quaternion FromAxisAngle(Fix64Vec3 axis, Fix64 angle)
    {
        Fix64 half = angle / (Fix64)2;
        Fix64 s = Fix64.Sin(half);
        Fix64 c = Fix64.Cos(half);
        return new(axis.X * s, axis.Y * s, axis.Z * s, c);
    }

    // --- Operators ---

    /// <summary>Grassmann (quaternion) product. Composes rotations: (a * b) applies b first, then a.</summary>
    public static Fix64Quaternion operator *(Fix64Quaternion a, Fix64Quaternion b) => new(
        a.W * b.X + a.X * b.W + a.Y * b.Z - a.Z * b.Y,
        a.W * b.Y - a.X * b.Z + a.Y * b.W + a.Z * b.X,
        a.W * b.Z + a.X * b.Y - a.Y * b.X + a.Z * b.W,
        a.W * b.W - a.X * b.X - a.Y * b.Y - a.Z * b.Z);

    /// <summary>Negate all components (produces an equivalent rotation in opposite hemisphere).</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Fix64Quaternion operator -(Fix64Quaternion q) => new(-q.X, -q.Y, -q.Z, -q.W);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator ==(Fix64Quaternion a, Fix64Quaternion b)
        => a.X == b.X && a.Y == b.Y && a.Z == b.Z && a.W == b.W;
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator !=(Fix64Quaternion a, Fix64Quaternion b) => !(a == b);

    // --- Core ops ---

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Fix64Quaternion Conjugate() => new(-X, -Y, -Z, W);

    public Fix64Quaternion Inverse()
    {
        Fix64 lenSq = LengthSquared();
        if (lenSq == Fix64.Zero) throw new DivideByZeroException("Cannot invert a zero quaternion.");
        return new(-X / lenSq, -Y / lenSq, -Z / lenSq, W / lenSq);
    }

    public Fix64Quaternion Normalize()
    {
        Fix64 len = Length();
        if (len == Fix64.Zero) throw new DivideByZeroException("Cannot normalize a zero quaternion.");
        return new(X / len, Y / len, Z / len, W / len);
    }

    public Fix64 LengthSquared() => X * X + Y * Y + Z * Z + W * W;
    public Fix64 Length() => Fix64.Sqrt(LengthSquared());

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Fix64 Dot(Fix64Quaternion a, Fix64Quaternion b)
        => a.X * b.X + a.Y * b.Y + a.Z * b.Z + a.W * b.W;

    /// <summary>
    /// Rotate a vector by this quaternion.
    /// Uses the optimized formula: v' = v + 2w(q.xyz × v) + 2(q.xyz × (q.xyz × v)).
    /// Assumes this quaternion is unit-length.
    /// </summary>
    public Fix64Vec3 Rotate(Fix64Vec3 v)
    {
        var u = new Fix64Vec3(X, Y, Z);
        var uv = Fix64Vec3.Cross(u, v);
        var uuv = Fix64Vec3.Cross(u, uv);
        return v + uv * ((Fix64)2 * W) + uuv * (Fix64)2;
    }

    // --- Interop ---

    public static explicit operator Quaternion(Fix64Quaternion q) => new((float)q.X, (float)q.Y, (float)q.Z, (float)q.W);
    public static explicit operator Fix64Quaternion(Quaternion q) => new((Fix64)q.X, (Fix64)q.Y, (Fix64)q.Z, (Fix64)q.W);

    // --- Equality ---

    public bool Equals(Fix64Quaternion other) => X == other.X && Y == other.Y && Z == other.Z && W == other.W;
    public override bool Equals(object? obj) => obj is Fix64Quaternion other && Equals(other);
    public override int GetHashCode() => HashCode.Combine(X.RawValue, Y.RawValue, Z.RawValue, W.RawValue);

    // --- Formatting ---
    public override string ToString() => ToString("G", CultureInfo.InvariantCulture);
    public string ToString(string? format, IFormatProvider? provider)
        => $"Q({X.ToString(format, provider)}, {Y.ToString(format, provider)}, {Z.ToString(format, provider)}, {W.ToString(format, provider)})";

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
