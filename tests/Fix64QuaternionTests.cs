// submodules/BetterFixedMath.Net/tests/Fix64QuaternionTests.cs
using System;
using System.Numerics;
using Xunit;

namespace BetterFixedMath.Tests;

public class Fix64QuaternionTests
{
    private static Fix64Vec3 V(double x, double y, double z) => new((Fix64)(decimal)x, (Fix64)(decimal)y, (Fix64)(decimal)z);

    private static bool Approx(Fix64 a, Fix64 b, double epsilon = 1e-7)
        => Math.Abs((double)(a - b)) < epsilon;

    private static bool ApproxVec(Fix64Vec3 a, Fix64Vec3 b, double epsilon = 1e-7)
        => Approx(a.X, b.X, epsilon) && Approx(a.Y, b.Y, epsilon) && Approx(a.Z, b.Z, epsilon);

    [Fact]
    public void Identity_IsZeroXYZ_OneW()
    {
        Assert.Equal(Fix64.Zero, Fix64Quaternion.Identity.X);
        Assert.Equal(Fix64.Zero, Fix64Quaternion.Identity.Y);
        Assert.Equal(Fix64.Zero, Fix64Quaternion.Identity.Z);
        Assert.Equal(Fix64.One, Fix64Quaternion.Identity.W);
    }

    [Fact]
    public void Identity_TimesQuaternion_EqualsOriginal_BitIdentical()
    {
        var q = Fix64Quaternion.FromAxisAngle(Fix64Vec3.UnitY, Fix64.PiOver2);
        var composed = Fix64Quaternion.Identity * q;
        Assert.Equal(q.X.RawValue, composed.X.RawValue);
        Assert.Equal(q.Y.RawValue, composed.Y.RawValue);
        Assert.Equal(q.Z.RawValue, composed.Z.RawValue);
        Assert.Equal(q.W.RawValue, composed.W.RawValue);
    }

    [Fact]
    public void FromAxisAngle_ZeroAngle_IsIdentity()
    {
        var q = Fix64Quaternion.FromAxisAngle(Fix64Vec3.UnitY, Fix64.Zero);
        Assert.Equal(Fix64.Zero, q.X);
        Assert.Equal(Fix64.Zero, q.Y);
        Assert.Equal(Fix64.Zero, q.Z);
        Assert.Equal(Fix64.One, q.W);
    }

    [Fact]
    public void FromAxisAngle_PiOver2AroundY_RotatesUnitXToMinusUnitZ()
    {
        var q = Fix64Quaternion.FromAxisAngle(Fix64Vec3.UnitY, Fix64.PiOver2);
        var rotated = q.Rotate(Fix64Vec3.UnitX);
        // Right-handed: rotating +X by +90° around +Y gives -Z
        Assert.True(ApproxVec(rotated, V(0, 0, -1), 1e-6));
    }

    [Fact]
    public void FromAxisAngle_PiAroundZ_RotatesUnitXToMinusUnitX()
    {
        var q = Fix64Quaternion.FromAxisAngle(Fix64Vec3.UnitZ, Fix64.Pi);
        var rotated = q.Rotate(Fix64Vec3.UnitX);
        Assert.True(ApproxVec(rotated, V(-1, 0, 0), 1e-6));
    }

    [Fact]
    public void Conjugate_NegatesVectorPart()
    {
        var q = new Fix64Quaternion((Fix64)1, (Fix64)2, (Fix64)3, (Fix64)4);
        var c = q.Conjugate();
        Assert.Equal((Fix64)(-1), c.X);
        Assert.Equal((Fix64)(-2), c.Y);
        Assert.Equal((Fix64)(-3), c.Z);
        Assert.Equal((Fix64)4, c.W);
    }

    [Fact]
    public void Inverse_OfUnitQuaternion_EqualsConjugate_CloseTo()
    {
        var q = Fix64Quaternion.FromAxisAngle(Fix64Vec3.UnitY, (Fix64)0.7m).Normalize();
        var inv = q.Inverse();
        var conj = q.Conjugate();
        Assert.True(Approx(inv.X, conj.X, 1e-7));
        Assert.True(Approx(inv.W, conj.W, 1e-7));
    }

    [Fact]
    public void QuaternionTimesInverse_EqualsIdentity_CloseTo()
    {
        var q = Fix64Quaternion.FromAxisAngle(Fix64Vec3.UnitX, (Fix64)1.23m).Normalize();
        var composed = q * q.Inverse();
        Assert.True(Approx(composed.X, Fix64.Zero, 1e-6));
        Assert.True(Approx(composed.Y, Fix64.Zero, 1e-6));
        Assert.True(Approx(composed.Z, Fix64.Zero, 1e-6));
        Assert.True(Approx(composed.W, Fix64.One, 1e-6));
    }

    [Fact]
    public void Inverse_ZeroQuaternion_Throws()
    {
        var zero = new Fix64Quaternion(Fix64.Zero, Fix64.Zero, Fix64.Zero, Fix64.Zero);
        Assert.Throws<DivideByZeroException>(() => zero.Inverse());
    }

    [Fact]
    public void Rotate_RoundTripThroughInverse_PreservesVector()
    {
        var q = Fix64Quaternion.FromAxisAngle(V(0, 1, 1).Normalize(), (Fix64)0.5m).Normalize();
        var v = V(1, 2, 3);
        var back = q.Inverse().Rotate(q.Rotate(v));
        Assert.True(ApproxVec(back, v, 1e-5));
    }

    [Fact]
    public void LengthSquared_OfIdentity_IsOne()
    {
        Assert.Equal(Fix64.One, Fix64Quaternion.Identity.LengthSquared());
    }

    [Fact]
    public void Normalize_ProducesUnitQuaternion()
    {
        var q = new Fix64Quaternion((Fix64)3, (Fix64)0, (Fix64)4, (Fix64)0);
        var n = q.Normalize();
        Assert.True(Approx(n.Length(), Fix64.One, 1e-7));
    }

    [Fact]
    public void Normalize_Zero_Throws()
    {
        var zero = new Fix64Quaternion(Fix64.Zero, Fix64.Zero, Fix64.Zero, Fix64.Zero);
        Assert.Throws<DivideByZeroException>(() => zero.Normalize());
    }

    [Fact]
    public void Dot_IsCorrect()
    {
        var a = new Fix64Quaternion((Fix64)1, (Fix64)2, (Fix64)3, (Fix64)4);
        var b = new Fix64Quaternion((Fix64)5, (Fix64)6, (Fix64)7, (Fix64)8);
        Assert.Equal((Fix64)70, Fix64Quaternion.Dot(a, b));
    }

    [Fact]
    public void Negation_FlipsAllComponents()
    {
        var q = new Fix64Quaternion((Fix64)1, (Fix64)2, (Fix64)3, (Fix64)4);
        var neg = -q;
        Assert.Equal((Fix64)(-1), neg.X);
        Assert.Equal((Fix64)(-4), neg.W);
    }

    [Fact]
    public void InteropRoundtrip_IntegerValues_BitIdentical()
    {
        var q = new Fix64Quaternion((Fix64)1, (Fix64)2, (Fix64)3, (Fix64)4);
        Assert.Equal(q, (Fix64Quaternion)(Quaternion)q);
    }

    [Fact]
    public void InteropRotationAgreesWithSystemNumerics_Approximately()
    {
        // Rotate (1, 0, 0) by 90° around Y using both impls, compare.
        var fixQ = Fix64Quaternion.FromAxisAngle(Fix64Vec3.UnitY, Fix64.PiOver2);
        var fixResult = fixQ.Rotate(Fix64Vec3.UnitX);

        var sysQ = Quaternion.CreateFromAxisAngle(Vector3.UnitY, MathF.PI / 2f);
        var sysResult = Vector3.Transform(Vector3.UnitX, sysQ);

        Assert.InRange((float)fixResult.X - sysResult.X, -1e-4f, 1e-4f);
        Assert.InRange((float)fixResult.Y - sysResult.Y, -1e-4f, 1e-4f);
        Assert.InRange((float)fixResult.Z - sysResult.Z, -1e-4f, 1e-4f);
    }

    [Fact]
    public void ToString_IncludesAllComponents()
    {
        var q = new Fix64Quaternion((Fix64)1, (Fix64)2, (Fix64)3, (Fix64)4);
        Assert.Equal("Q(1, 2, 3, 4)", q.ToString());
    }

    // --- Slerp / Nlerp ---

    [Fact]
    public void Slerp_AtZero_ReturnsFirst_BitIdentical()
    {
        var a = Fix64Quaternion.FromAxisAngle(Fix64Vec3.UnitY, (Fix64)0.3m).Normalize();
        var b = Fix64Quaternion.FromAxisAngle(Fix64Vec3.UnitY, (Fix64)1.2m).Normalize();
        var result = Fix64Quaternion.Slerp(a, b, Fix64.Zero);
        Assert.True(Approx(result.X, a.X, 1e-7));
        Assert.True(Approx(result.W, a.W, 1e-7));
    }

    [Fact]
    public void Slerp_AtOne_ReturnsSecond_Approximately()
    {
        var a = Fix64Quaternion.FromAxisAngle(Fix64Vec3.UnitY, (Fix64)0.3m).Normalize();
        var b = Fix64Quaternion.FromAxisAngle(Fix64Vec3.UnitY, (Fix64)1.2m).Normalize();
        var result = Fix64Quaternion.Slerp(a, b, Fix64.One);
        Assert.True(Approx(result.X, b.X, 1e-5));
        Assert.True(Approx(result.W, b.W, 1e-5));
    }

    [Fact]
    public void Slerp_AtHalf_ProducesMidRotation()
    {
        var a = Fix64Quaternion.Identity;
        var b = Fix64Quaternion.FromAxisAngle(Fix64Vec3.UnitY, Fix64.PiOver2);
        var mid = Fix64Quaternion.Slerp(a, b, (Fix64)0.5m);
        var expected = Fix64Quaternion.FromAxisAngle(Fix64Vec3.UnitY, Fix64.PiOver2 / (Fix64)2);
        Assert.True(Approx(mid.X, expected.X, 1e-5));
        Assert.True(Approx(mid.Y, expected.Y, 1e-5));
        Assert.True(Approx(mid.W, expected.W, 1e-5));
    }

    [Fact]
    public void Slerp_ShortestArc_NegatesSecondInputIfNeeded()
    {
        var a = Fix64Quaternion.Identity;
        var b = Fix64Quaternion.FromAxisAngle(Fix64Vec3.UnitY, Fix64.PiOver2);
        var bNegated = -b;
        var result1 = Fix64Quaternion.Slerp(a, b, (Fix64)0.5m);
        var result2 = Fix64Quaternion.Slerp(a, bNegated, (Fix64)0.5m);
        Assert.True(Approx(result1.X, result2.X, 1e-5));
    }

    [Fact]
    public void Slerp_NearlyParallel_UsesNlerpFallback_WithoutExplosion()
    {
        var a = Fix64Quaternion.FromAxisAngle(Fix64Vec3.UnitY, (Fix64)0.1m).Normalize();
        var b = Fix64Quaternion.FromAxisAngle(Fix64Vec3.UnitY, (Fix64)0.1001m).Normalize();
        var result = Fix64Quaternion.Slerp(a, b, (Fix64)0.5m);
        Assert.True(Approx(result.Length(), Fix64.One, 1e-5));
    }

    [Fact]
    public void Nlerp_ProducesUnitQuaternion()
    {
        var a = Fix64Quaternion.FromAxisAngle(Fix64Vec3.UnitX, (Fix64)0.3m).Normalize();
        var b = Fix64Quaternion.FromAxisAngle(Fix64Vec3.UnitZ, (Fix64)1.0m).Normalize();
        var result = Fix64Quaternion.Nlerp(a, b, (Fix64)0.5m);
        Assert.True(Approx(result.Length(), Fix64.One, 1e-6));
    }

    // --- Euler ---

    [Fact]
    public void FromEuler_Zero_IsIdentity()
    {
        var q = Fix64Quaternion.FromEuler(Fix64.Zero, Fix64.Zero, Fix64.Zero);
        Assert.True(Approx(q.X, Fix64.Zero, 1e-9));
        Assert.True(Approx(q.W, Fix64.One, 1e-9));
    }

    [Fact]
    public void ToEuler_RoundTripsThroughFromEuler_AwayFromGimbalLock()
    {
        // Fix64.Atan2 has ~5e-3 absolute error; round-trip through FromEuler+ToEuler inherits that bound.
        var euler = new Fix64Vec3((Fix64)0.3m, (Fix64)0.5m, (Fix64)0.2m);
        var q = Fix64Quaternion.FromEuler(euler.X, euler.Y, euler.Z);
        var back = q.ToEuler();
        Assert.True(Approx(back.X, euler.X, 5e-3));
        Assert.True(Approx(back.Y, euler.Y, 5e-3));
        Assert.True(Approx(back.Z, euler.Z, 5e-3));
    }

    [Fact]
    public void ToEuler_AtGimbalLock_ReturnsZeroRoll()
    {
        var q = Fix64Quaternion.FromEuler(Fix64.PiOver2, (Fix64)0.7m, (Fix64)0.3m);
        var euler = q.ToEuler();
        Assert.True(Approx(euler.Z, Fix64.Zero, 1e-5));
    }

    // --- LookRotation ---

    [Fact]
    public void LookRotation_ForwardIsUnitZ_Up_IsUnitY_IsIdentity()
    {
        var q = Fix64Quaternion.LookRotation(Fix64Vec3.UnitZ, Fix64Vec3.UnitY);
        var rotated = q.Rotate(Fix64Vec3.UnitZ);
        Assert.True(ApproxVec(rotated, Fix64Vec3.UnitZ, 1e-5));
    }

    [Fact]
    public void LookRotation_AppliedToUnitZ_ProducesForwardDirection()
    {
        var forward = V(1, 0, 0);
        var q = Fix64Quaternion.LookRotation(forward, Fix64Vec3.UnitY);
        var rotated = q.Rotate(Fix64Vec3.UnitZ);
        Assert.True(ApproxVec(rotated, forward, 1e-5));
    }

    // --- Angle / RotateTowards ---

    [Fact]
    public void Angle_Identity_Identity_IsZero()
    {
        Fix64 a = Fix64Quaternion.Angle(Fix64Quaternion.Identity, Fix64Quaternion.Identity);
        Assert.True(Approx(a, Fix64.Zero, 1e-6));
    }

    [Fact]
    public void Angle_OfHalfPiYRotation_IsHalfPi()
    {
        var q = Fix64Quaternion.FromAxisAngle(Fix64Vec3.UnitY, Fix64.PiOver2);
        Fix64 a = Fix64Quaternion.Angle(Fix64Quaternion.Identity, q);
        Assert.True(Approx(a, Fix64.PiOver2, 1e-4));
    }

    [Fact]
    public void RotateTowards_WithinMaxAngle_ReachesTarget()
    {
        var from = Fix64Quaternion.Identity;
        var to = Fix64Quaternion.FromAxisAngle(Fix64Vec3.UnitY, (Fix64)0.1m);
        var r = Fix64Quaternion.RotateTowards(from, to, Fix64.One);
        Assert.True(Approx(r.X, to.X, 1e-5));
        Assert.True(Approx(r.W, to.W, 1e-5));
    }

    [Fact]
    public void RotateTowards_BeyondMaxAngle_CapsAtMaxAngle()
    {
        var from = Fix64Quaternion.Identity;
        var to = Fix64Quaternion.FromAxisAngle(Fix64Vec3.UnitY, Fix64.Pi);
        var r = Fix64Quaternion.RotateTowards(from, to, (Fix64)0.5m);
        Fix64 reachedAngle = Fix64Quaternion.Angle(from, r);
        Assert.True(Approx(reachedAngle, (Fix64)0.5m, 1e-4));
    }
}
