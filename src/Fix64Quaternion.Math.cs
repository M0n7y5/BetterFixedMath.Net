// submodules/BetterFixedMath.Net/src/Fix64Quaternion.Math.cs
using System;
using System.Runtime.CompilerServices;

namespace BetterFixedMath;

public readonly partial struct Fix64Quaternion
{
    /// <summary>Small-angle threshold for Slerp's Nlerp fallback. |dot| &gt; this switches to Nlerp.</summary>
    private static readonly Fix64 SlerpFallbackThreshold = Fix64.FromRaw(0x0000_FFFE_0000);   // ≈ 0.99999

    /// <summary>
    /// Spherical linear interpolation with shortest-arc handling and Nlerp fallback
    /// when the two quaternions are nearly parallel.
    /// </summary>
    public static Fix64Quaternion Slerp(Fix64Quaternion a, Fix64Quaternion b, Fix64 t)
    {
        Fix64 dot = Dot(a, b);

        // Shortest-arc: negate b if the inputs are on opposite hemispheres.
        if (dot < Fix64.Zero)
        {
            b = -b;
            dot = -dot;
        }

        if (dot > SlerpFallbackThreshold)
        {
            // Quaternions are nearly parallel — use Nlerp to avoid division by near-zero sin.
            return NlerpUnchecked(a, b, t);
        }

        Fix64 theta = Fix64.Acos(dot);
        Fix64 sinTheta = Fix64.Sin(theta);
        Fix64 wa = Fix64.Sin((Fix64.One - t) * theta) / sinTheta;
        Fix64 wb = Fix64.Sin(t * theta) / sinTheta;
        return new(
            a.X * wa + b.X * wb,
            a.Y * wa + b.Y * wb,
            a.Z * wa + b.Z * wb,
            a.W * wa + b.W * wb);
    }

    /// <summary>Normalized lerp with shortest-arc handling. Faster than Slerp; non-constant angular velocity.</summary>
    public static Fix64Quaternion Nlerp(Fix64Quaternion a, Fix64Quaternion b, Fix64 t)
    {
        if (Dot(a, b) < Fix64.Zero) b = -b;
        return NlerpUnchecked(a, b, t);
    }

    // Internal: Nlerp without sign flip (caller has already handled shortest-arc).
    private static Fix64Quaternion NlerpUnchecked(Fix64Quaternion a, Fix64Quaternion b, Fix64 t)
    {
        Fix64 oneMinusT = Fix64.One - t;
        var raw = new Fix64Quaternion(
            a.X * oneMinusT + b.X * t,
            a.Y * oneMinusT + b.Y * t,
            a.Z * oneMinusT + b.Z * t,
            a.W * oneMinusT + b.W * t);
        return raw.Normalize();
    }

    /// <summary>
    /// Build a quaternion from Euler angles (radians). Rotation order: X (pitch), then Y (yaw), then Z (roll),
    /// matching System.Numerics.Quaternion.CreateFromYawPitchRoll conceptually (note param order is pitch, yaw, roll here).
    /// </summary>
    public static Fix64Quaternion FromEuler(Fix64 pitch, Fix64 yaw, Fix64 roll)
    {
        Fix64 halfPitch = pitch / (Fix64)2;
        Fix64 halfYaw = yaw / (Fix64)2;
        Fix64 halfRoll = roll / (Fix64)2;

        Fix64 sp = Fix64.Sin(halfPitch), cp = Fix64.Cos(halfPitch);
        Fix64 sy = Fix64.Sin(halfYaw),   cy = Fix64.Cos(halfYaw);
        Fix64 sr = Fix64.Sin(halfRoll),  cr = Fix64.Cos(halfRoll);

        return new(
            cy * sp * cr + sy * cp * sr,
            sy * cp * cr - cy * sp * sr,
            cy * cp * sr - sy * sp * cr,
            cy * cp * cr + sy * sp * sr);
    }

    /// <summary>
    /// Extract Euler angles (pitch, yaw, roll) in radians from this quaternion.
    /// At pitch ≈ ±π/2 (gimbal lock), yaw is set and roll is zeroed (matching System.Numerics convention).
    /// </summary>
    /// <summary>Threshold for gimbal-lock detection in ToEuler. |sinp| above this collapses to single-axis.</summary>
    private static readonly Fix64 GimbalLockThreshold = (Fix64)0.9999m;   // leaves ~0.5 deg of headroom

    public Fix64Vec3 ToEuler()
    {
        // Standard YXZ (Q = Ry * Rx * Rz) Euler extraction.
        Fix64 sinp = (Fix64)2 * (W * X - Y * Z);
        Fix64 pitch;
        Fix64 yaw;
        Fix64 roll;

        if (sinp >= GimbalLockThreshold)
        {
            // North-pole gimbal lock: pitch ≈ +π/2; yaw absorbs roll.
            pitch = Fix64.PiOver2;
            yaw = (Fix64)2 * Fix64.Atan2(Y, W);
            roll = Fix64.Zero;
        }
        else if (sinp <= -GimbalLockThreshold)
        {
            // South-pole gimbal lock: pitch ≈ -π/2; yaw absorbs roll.
            pitch = -Fix64.PiOver2;
            yaw = -(Fix64)2 * Fix64.Atan2(Y, W);
            roll = Fix64.Zero;
        }
        else
        {
            pitch = Fix64.Asin(sinp);
            yaw = Fix64.Atan2((Fix64)2 * (W * Y + Z * X), Fix64.One - (Fix64)2 * (X * X + Y * Y));
            roll = Fix64.Atan2((Fix64)2 * (W * Z + X * Y), Fix64.One - (Fix64)2 * (X * X + Z * Z));
        }
        return new Fix64Vec3(pitch, yaw, roll);
    }

    /// <summary>Build a quaternion representing a rotation that looks along `forward` with `up` as the up-hint.</summary>
    public static Fix64Quaternion LookRotation(Fix64Vec3 forward, Fix64Vec3 up)
    {
        Fix64Vec3 f = forward.Normalize();
        Fix64Vec3 r = Fix64Vec3.Cross(up, f).Normalize();
        Fix64Vec3 u = Fix64Vec3.Cross(f, r);

        // Build quaternion from orthonormal basis (r, u, f) using standard from-rotation-matrix conversion.
        Fix64 trace = r.X + u.Y + f.Z;
        if (trace > Fix64.Zero)
        {
            Fix64 s = Fix64.Sqrt(trace + Fix64.One) * (Fix64)2;
            return new(
                (u.Z - f.Y) / s,
                (f.X - r.Z) / s,
                (r.Y - u.X) / s,
                s / (Fix64)4);
        }
        else if (r.X > u.Y && r.X > f.Z)
        {
            Fix64 s = Fix64.Sqrt(Fix64.One + r.X - u.Y - f.Z) * (Fix64)2;
            return new(
                s / (Fix64)4,
                (u.X + r.Y) / s,
                (f.X + r.Z) / s,
                (u.Z - f.Y) / s);
        }
        else if (u.Y > f.Z)
        {
            Fix64 s = Fix64.Sqrt(Fix64.One + u.Y - r.X - f.Z) * (Fix64)2;
            return new(
                (u.X + r.Y) / s,
                s / (Fix64)4,
                (f.Y + u.Z) / s,
                (f.X - r.Z) / s);
        }
        else
        {
            Fix64 s = Fix64.Sqrt(Fix64.One + f.Z - r.X - u.Y) * (Fix64)2;
            return new(
                (f.X + r.Z) / s,
                (f.Y + u.Z) / s,
                s / (Fix64)4,
                (r.Y - u.X) / s);
        }
    }

    /// <summary>Angle between two unit quaternions, in radians, in [0, π].</summary>
    public static Fix64 Angle(Fix64Quaternion a, Fix64Quaternion b)
    {
        Fix64 dot = Fix64.Abs(Dot(a, b));
        if (dot > Fix64.One) dot = Fix64.One;     // clamp sub-ULP drift
        return (Fix64)2 * Fix64.Acos(dot);
    }

    /// <summary>
    /// Rotate from `from` toward `to`, never stepping more than `maxAngle` radians.
    /// If the angular difference is &lt;= maxAngle, returns `to` directly.
    /// </summary>
    public static Fix64Quaternion RotateTowards(Fix64Quaternion from, Fix64Quaternion to, Fix64 maxAngle)
    {
        Fix64 currentAngle = Angle(from, to);
        if (currentAngle == Fix64.Zero) return to;
        Fix64 t = Fix64.Min(Fix64.One, maxAngle / currentAngle);
        return Slerp(from, to, t);
    }
}
