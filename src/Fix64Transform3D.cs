// submodules/BetterFixedMath.Net/src/Fix64Transform3D.cs
using System;
using System.Globalization;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace BetterFixedMath;

/// <summary>
/// Rigid-plus-scale transform: origin (translation) + rotation (quaternion) + per-axis scale.
/// Matches Godot's Transform3D model conceptually, with quaternion-based basis for efficiency
/// and clean Fix64 arithmetic.
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public readonly partial struct Fix64Transform3D
    : IEquatable<Fix64Transform3D>, ISpanFormattable, IUtf8SpanFormattable
{
    public readonly Fix64Vec3 Origin;
    public readonly Fix64Quaternion Rotation;
    public readonly Fix64Vec3 Scale;

    public static readonly Fix64Transform3D Identity =
        new(Fix64Vec3.Zero, Fix64Quaternion.Identity, Fix64Vec3.One);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Fix64Transform3D(Fix64Vec3 origin, Fix64Quaternion rotation, Fix64Vec3 scale)
    {
        Origin = origin; Rotation = rotation; Scale = scale;
    }

    // --- Construction helpers ---

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Fix64Transform3D FromPosition(Fix64Vec3 p)
        => new(p, Fix64Quaternion.Identity, Fix64Vec3.One);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Fix64Transform3D FromRotation(Fix64Quaternion q)
        => new(Fix64Vec3.Zero, q, Fix64Vec3.One);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Fix64Transform3D FromPositionRotation(Fix64Vec3 p, Fix64Quaternion q)
        => new(p, q, Fix64Vec3.One);

    // --- Composition ---

    /// <summary>
    /// Parent * child composition: (a * b).TransformPoint(p) == a.TransformPoint(b.TransformPoint(p)).
    /// </summary>
    public static Fix64Transform3D operator *(Fix64Transform3D a, Fix64Transform3D b)
    {
        Fix64Vec3 scaledChildOrigin = new(a.Scale.X * b.Origin.X, a.Scale.Y * b.Origin.Y, a.Scale.Z * b.Origin.Z);
        Fix64Vec3 newOrigin = a.Origin + a.Rotation.Rotate(scaledChildOrigin);
        return new(newOrigin, a.Rotation * b.Rotation, a.Scale * b.Scale);
    }

    // --- Point / direction transforms ---

    public Fix64Vec3 TransformPoint(Fix64Vec3 p)
    {
        Fix64Vec3 scaled = new(Scale.X * p.X, Scale.Y * p.Y, Scale.Z * p.Z);
        return Origin + Rotation.Rotate(scaled);
    }

    public Fix64Vec3 TransformDirection(Fix64Vec3 v)
    {
        Fix64Vec3 scaled = new(Scale.X * v.X, Scale.Y * v.Y, Scale.Z * v.Z);
        return Rotation.Rotate(scaled);
    }

    public Fix64Vec3 InverseTransformPoint(Fix64Vec3 p)
    {
        Fix64Vec3 delta = p - Origin;
        Fix64Vec3 rotatedBack = Rotation.Inverse().Rotate(delta);
        return new(rotatedBack.X / Scale.X, rotatedBack.Y / Scale.Y, rotatedBack.Z / Scale.Z);
    }

    public Fix64Vec3 InverseTransformDirection(Fix64Vec3 v)
    {
        Fix64Vec3 rotatedBack = Rotation.Inverse().Rotate(v);
        return new(rotatedBack.X / Scale.X, rotatedBack.Y / Scale.Y, rotatedBack.Z / Scale.Z);
    }

    // --- Inverse / affine inverse ---

    /// <summary>
    /// Rigid inverse: assumes uniform (or unit) scale. Cheaper than AffineInverse().
    /// For non-uniform scale, <see cref="TransformPoint"/> cannot be round-tripped by
    /// composing this inverse as a new transform — use <see cref="InverseTransformPoint"/>
    /// (or <see cref="InverseTransformDirection"/>) directly instead.
    /// </summary>
    public Fix64Transform3D Inverse()
    {
        Fix64Quaternion invR = Rotation.Inverse();
        Fix64Vec3 invOrigin = invR.Rotate(-Origin);
        Fix64Vec3 invScale = new(Fix64.One / Scale.X, Fix64.One / Scale.Y, Fix64.One / Scale.Z);
        return new(invOrigin, invR, invScale);
    }

    /// <summary>
    /// Inverse that applies inverse scale in the parent frame (order: un-translate, un-rotate, un-scale).
    /// Round-trips <see cref="TransformPoint"/> only for uniform scale because a TRS transform applies
    /// scale in the local frame (scale-then-rotate). For non-uniform scale, use
    /// <see cref="InverseTransformPoint"/> directly — it composes the correct scale-at-the-end inversion
    /// that cannot be expressed as a new TRS transform.
    /// </summary>
    public Fix64Transform3D AffineInverse()
    {
        Fix64Vec3 invScale = new(Fix64.One / Scale.X, Fix64.One / Scale.Y, Fix64.One / Scale.Z);
        Fix64Quaternion invR = Rotation.Inverse();
        Fix64Vec3 rotatedOrigin = invR.Rotate(Origin);
        Fix64Vec3 invOrigin = new(-invScale.X * rotatedOrigin.X, -invScale.Y * rotatedOrigin.Y, -invScale.Z * rotatedOrigin.Z);
        return new(invOrigin, invR, invScale);
    }

    /// <summary>Strip scale (reset to One) and renormalize rotation.</summary>
    public Fix64Transform3D Orthonormalized()
        => new(Origin, Rotation.Normalize(), Fix64Vec3.One);

    // --- Looking-at ---

    public static Fix64Transform3D LookingAt(Fix64Vec3 origin, Fix64Vec3 target, Fix64Vec3 up)
    {
        Fix64Vec3 forward = (target - origin).Normalize();
        Fix64Quaternion q = Fix64Quaternion.LookRotation(forward, up);
        return new(origin, q, Fix64Vec3.One);
    }

    // --- Interpolation ---

    public static Fix64Transform3D Lerp(Fix64Transform3D a, Fix64Transform3D b, Fix64 t)
    {
        return new(
            Fix64Vec3.Lerp(a.Origin, b.Origin, t),
            Fix64Quaternion.Slerp(a.Rotation, b.Rotation, t),
            Fix64Vec3.Lerp(a.Scale, b.Scale, t));
    }

    // --- System.Numerics.Matrix4x4 interop (methods, not operators) ---

    /// <summary>Compose this transform into a System.Numerics.Matrix4x4 (row-major, SRT order).</summary>
    public Matrix4x4 ToSystemMatrix()
    {
        var scale = Matrix4x4.CreateScale((float)Scale.X, (float)Scale.Y, (float)Scale.Z);
        var rotation = Matrix4x4.CreateFromQuaternion((Quaternion)Rotation);
        var translation = Matrix4x4.CreateTranslation((float)Origin.X, (float)Origin.Y, (float)Origin.Z);
        return scale * rotation * translation;
    }

    /// <summary>Decompose a System.Numerics.Matrix4x4 into a transform.</summary>
    public static Fix64Transform3D FromSystemMatrix(Matrix4x4 m)
    {
        if (!Matrix4x4.Decompose(m, out var scale, out var rotation, out var translation))
            throw new ArgumentException("Matrix cannot be decomposed into a transform.", nameof(m));
        return new(
            new Fix64Vec3((Fix64)translation.X, (Fix64)translation.Y, (Fix64)translation.Z),
            new Fix64Quaternion((Fix64)rotation.X, (Fix64)rotation.Y, (Fix64)rotation.Z, (Fix64)rotation.W),
            new Fix64Vec3((Fix64)scale.X, (Fix64)scale.Y, (Fix64)scale.Z));
    }

    // --- Equality ---

    public bool Equals(Fix64Transform3D other)
        => Origin.Equals(other.Origin) && Rotation.Equals(other.Rotation) && Scale.Equals(other.Scale);
    public override bool Equals(object? obj) => obj is Fix64Transform3D other && Equals(other);
    public override int GetHashCode() => HashCode.Combine(Origin, Rotation, Scale);

    public static bool operator ==(Fix64Transform3D a, Fix64Transform3D b) => a.Equals(b);
    public static bool operator !=(Fix64Transform3D a, Fix64Transform3D b) => !a.Equals(b);

    // --- Formatting ---

    public override string ToString() => ToString("G", CultureInfo.InvariantCulture);
    public string ToString(string? format, IFormatProvider? provider)
        => $"T(origin={Origin.ToString(format, provider)}, rotation={Rotation.ToString(format, provider)}, scale={Scale.ToString(format, provider)})";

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
