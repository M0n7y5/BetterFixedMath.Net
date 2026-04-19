// submodules/BetterFixedMath.Net/tests/Fix64Transform3DTests.cs
using System;
using System.Numerics;
using Xunit;

namespace BetterFixedMath.Tests;

public class Fix64Transform3DTests
{
    private static Fix64Vec3 V(double x, double y, double z) => new((Fix64)(decimal)x, (Fix64)(decimal)y, (Fix64)(decimal)z);

    private static bool Approx(Fix64 a, Fix64 b, double epsilon = 1e-6)
        => Math.Abs((double)(a - b)) < epsilon;

    private static bool ApproxVec(Fix64Vec3 a, Fix64Vec3 b, double epsilon = 1e-6)
        => Approx(a.X, b.X, epsilon) && Approx(a.Y, b.Y, epsilon) && Approx(a.Z, b.Z, epsilon);

    [Fact]
    public void Identity_HasZeroOrigin_IdentityRotation_UnitScale()
    {
        Assert.Equal(Fix64Vec3.Zero, Fix64Transform3D.Identity.Origin);
        Assert.Equal(Fix64Quaternion.Identity, Fix64Transform3D.Identity.Rotation);
        Assert.Equal(Fix64Vec3.One, Fix64Transform3D.Identity.Scale);
    }

    [Fact]
    public void Identity_TimesTransform_EqualsTransform_BitIdentical()
    {
        var t = new Fix64Transform3D(
            V(1, 2, 3),
            Fix64Quaternion.FromAxisAngle(Fix64Vec3.UnitY, Fix64.PiOver2),
            V(2, 2, 2));
        var composed = Fix64Transform3D.Identity * t;
        Assert.Equal(t.Origin, composed.Origin);
        Assert.Equal(t.Rotation.X.RawValue, composed.Rotation.X.RawValue);
        Assert.Equal(t.Scale, composed.Scale);
    }

    [Fact]
    public void FromPosition_SetsOriginOnly()
    {
        var t = Fix64Transform3D.FromPosition(V(1, 2, 3));
        Assert.Equal(V(1, 2, 3), t.Origin);
        Assert.Equal(Fix64Quaternion.Identity, t.Rotation);
        Assert.Equal(Fix64Vec3.One, t.Scale);
    }

    [Fact]
    public void TransformPoint_Identity_IsIdentity()
    {
        var p = V(1, 2, 3);
        Assert.Equal(p, Fix64Transform3D.Identity.TransformPoint(p));
    }

    [Fact]
    public void TransformPoint_TranslationOnly_AddsOrigin()
    {
        var t = Fix64Transform3D.FromPosition(V(10, 20, 30));
        Assert.Equal(V(11, 22, 33), t.TransformPoint(V(1, 2, 3)));
    }

    [Fact]
    public void TransformPoint_RotationOnly_RotatesPoint()
    {
        var t = new Fix64Transform3D(
            Fix64Vec3.Zero,
            Fix64Quaternion.FromAxisAngle(Fix64Vec3.UnitY, Fix64.PiOver2),
            Fix64Vec3.One);
        var rotated = t.TransformPoint(Fix64Vec3.UnitX);
        Assert.True(ApproxVec(rotated, V(0, 0, -1), 1e-5));
    }

    [Fact]
    public void TransformPoint_ScaleOnly_ScalesPoint()
    {
        var t = new Fix64Transform3D(Fix64Vec3.Zero, Fix64Quaternion.Identity, V(2, 3, 4));
        Assert.Equal(V(2, 6, 12), t.TransformPoint(V(1, 2, 3)));
    }

    [Fact]
    public void TransformDirection_IgnoresTranslation()
    {
        var t = Fix64Transform3D.FromPosition(V(100, 200, 300));
        Assert.Equal(V(1, 0, 0), t.TransformDirection(V(1, 0, 0)));
    }

    [Fact]
    public void InverseTransformPoint_UndoesTransformPoint()
    {
        var t = new Fix64Transform3D(
            V(5, 6, 7),
            Fix64Quaternion.FromAxisAngle(Fix64Vec3.UnitY, (Fix64)0.5m).Normalize(),
            Fix64Vec3.One);
        var p = V(1, 2, 3);
        var transformed = t.TransformPoint(p);
        var back = t.InverseTransformPoint(transformed);
        Assert.True(ApproxVec(back, p, 1e-5));
    }

    [Fact]
    public void Compose_Associativity_HoldsWithinTolerance()
    {
        var a = new Fix64Transform3D(V(1, 0, 0), Fix64Quaternion.FromAxisAngle(Fix64Vec3.UnitY, (Fix64)0.3m).Normalize(), Fix64Vec3.One);
        var b = new Fix64Transform3D(V(0, 2, 0), Fix64Quaternion.FromAxisAngle(Fix64Vec3.UnitX, (Fix64)0.4m).Normalize(), Fix64Vec3.One);
        var c = new Fix64Transform3D(V(0, 0, 3), Fix64Quaternion.FromAxisAngle(Fix64Vec3.UnitZ, (Fix64)0.5m).Normalize(), Fix64Vec3.One);

        var p = V(10, 20, 30);
        var leftAssoc = (a * (b * c)).TransformPoint(p);
        var rightAssoc = ((a * b) * c).TransformPoint(p);
        Assert.True(ApproxVec(leftAssoc, rightAssoc, 1e-4));
    }

    [Fact]
    public void Compose_ParentChild_OrderMatchesManualComposition()
    {
        var parent = new Fix64Transform3D(V(10, 0, 0), Fix64Quaternion.FromAxisAngle(Fix64Vec3.UnitY, Fix64.PiOver2), Fix64Vec3.One);
        var child = Fix64Transform3D.FromPosition(V(1, 0, 0));

        var p = V(0, 0, 0);
        var direct = parent.TransformPoint(child.TransformPoint(p));
        var composed = (parent * child).TransformPoint(p);
        Assert.True(ApproxVec(direct, composed, 1e-5));
    }

    [Fact]
    public void Inverse_UndoesTransform_ForRigidTransform()
    {
        var t = new Fix64Transform3D(
            V(5, 6, 7),
            Fix64Quaternion.FromAxisAngle(Fix64Vec3.UnitY, (Fix64)0.5m).Normalize(),
            Fix64Vec3.One);
        var identity = t * t.Inverse();
        Assert.True(ApproxVec(identity.Origin, Fix64Vec3.Zero, 1e-4));
    }

    [Fact]
    public void AffineInverse_UndoesTransform_ForUniformScale()
    {
        // AffineInverse() returns a TRS whose TransformPoint is the correct inverse only when
        // scale is uniform; for non-uniform scale use InverseTransformPoint() directly.
        var t = new Fix64Transform3D(
            V(5, 6, 7),
            Fix64Quaternion.FromAxisAngle(Fix64Vec3.UnitY, (Fix64)0.5m).Normalize(),
            V(2, 2, 2));
        var p = V(1, 2, 3);
        var transformed = t.TransformPoint(p);
        var back = t.AffineInverse().TransformPoint(transformed);
        Assert.True(ApproxVec(back, p, 1e-3));
    }

    [Fact]
    public void Orthonormalized_ResetsScaleAndNormalizesRotation()
    {
        var q = new Fix64Quaternion((Fix64)3, (Fix64)4, (Fix64)0, (Fix64)0);
        var t = new Fix64Transform3D(V(1, 2, 3), q, V(5, 5, 5));
        var ortho = t.Orthonormalized();
        Assert.Equal(Fix64Vec3.One, ortho.Scale);
        Assert.True(Approx(ortho.Rotation.Length(), Fix64.One, 1e-6));
    }

    [Fact]
    public void LookingAt_FromOrigin_ToPlusX_ProducesCorrectRotation()
    {
        var t = Fix64Transform3D.LookingAt(Fix64Vec3.Zero, V(1, 0, 0), Fix64Vec3.UnitY);
        var forward = t.TransformDirection(Fix64Vec3.UnitZ);
        Assert.True(ApproxVec(forward, V(1, 0, 0), 1e-5));
    }

    [Fact]
    public void Lerp_AtZero_ReturnsFirst()
    {
        var a = new Fix64Transform3D(V(1, 2, 3), Fix64Quaternion.Identity, V(1, 1, 1));
        var b = new Fix64Transform3D(V(11, 22, 33), Fix64Quaternion.FromAxisAngle(Fix64Vec3.UnitY, Fix64.PiOver2), V(2, 2, 2));
        var r = Fix64Transform3D.Lerp(a, b, Fix64.Zero);
        Assert.True(ApproxVec(r.Origin, a.Origin, 1e-6));
    }

    [Fact]
    public void Lerp_AtOne_ReturnsSecond_Approximately()
    {
        var a = new Fix64Transform3D(V(1, 2, 3), Fix64Quaternion.Identity, V(1, 1, 1));
        var b = new Fix64Transform3D(V(11, 22, 33), Fix64Quaternion.FromAxisAngle(Fix64Vec3.UnitY, Fix64.PiOver2), V(2, 2, 2));
        var r = Fix64Transform3D.Lerp(a, b, Fix64.One);
        Assert.True(ApproxVec(r.Origin, b.Origin, 1e-4));
    }

    [Fact]
    public void MatrixRoundtrip_Identity_StaysIdentity()
    {
        var t = Fix64Transform3D.Identity;
        var m = t.ToSystemMatrix();
        var back = Fix64Transform3D.FromSystemMatrix(m);
        Assert.True(ApproxVec(back.Origin, t.Origin, 1e-4));
        Assert.True(ApproxVec(back.Scale, t.Scale, 1e-4));
    }

    [Fact]
    public void MatrixRoundtrip_NonIdentityTransform_PreservesOrigin_Approximately()
    {
        var t = new Fix64Transform3D(
            V(5, 6, 7),
            Fix64Quaternion.FromAxisAngle(Fix64Vec3.UnitY, (Fix64)0.5m).Normalize(),
            V(2, 3, 4));
        var back = Fix64Transform3D.FromSystemMatrix(t.ToSystemMatrix());
        Assert.True(ApproxVec(back.Origin, t.Origin, 1e-3));
    }

    [Fact]
    public void ToString_IncludesAllComponents()
    {
        var s = Fix64Transform3D.Identity.ToString();
        Assert.Contains("origin=", s);
        Assert.Contains("rotation=", s);
        Assert.Contains("scale=", s);
    }
}
