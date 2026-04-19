// submodules/BetterFixedMath.Net/tests/Fix64Vec3Tests.cs
using System;
using System.Globalization;
using System.Numerics;
using Xunit;

namespace BetterFixedMath.Tests;

public class Fix64Vec3Tests
{
    private static Fix64Vec3 V(double x, double y, double z) => new((Fix64)(decimal)x, (Fix64)(decimal)y, (Fix64)(decimal)z);

    [Fact]
    public void Constants_HaveExpectedValues()
    {
        Assert.Equal(Fix64.Zero, Fix64Vec3.Zero.X);
        Assert.Equal(Fix64.One, Fix64Vec3.One.X);
        Assert.Equal(V(1, 0, 0), Fix64Vec3.UnitX);
        Assert.Equal(V(0, 1, 0), Fix64Vec3.UnitY);
        Assert.Equal(V(0, 0, 1), Fix64Vec3.UnitZ);
    }

    [Fact]
    public void Addition_Subtraction_Negation_ComponentWise()
    {
        Assert.Equal(V(5, 7, 9), V(1, 2, 3) + V(4, 5, 6));
        Assert.Equal(V(-3, -3, -3), V(1, 2, 3) - V(4, 5, 6));
        Assert.Equal(V(-1, -2, -3), -V(1, 2, 3));
    }

    [Fact]
    public void MultiplicationVecVec_ScalarBothDirections()
    {
        Assert.Equal(V(4, 10, 18), V(1, 2, 3) * V(4, 5, 6));
        Assert.Equal(V(2, 4, 6), V(1, 2, 3) * (Fix64)2);
        Assert.Equal(V(2, 4, 6), (Fix64)2 * V(1, 2, 3));
    }

    [Fact]
    public void Division_ComponentAndScalar()
    {
        Assert.Equal(V(2, 2, 2), V(4, 8, 12) / V(2, 4, 6));
        Assert.Equal(V(2, 4, 6), V(4, 8, 12) / (Fix64)2);
    }

    [Fact]
    public void Equality_IsComponentWise()
    {
        Assert.True(V(1, 2, 3) == V(1, 2, 3));
        Assert.True(V(1, 2, 3) != V(1, 2, 4));
    }

    [Fact]
    public void LengthSquared_Narrow_IsCorrect()
    {
        Assert.Equal((Fix64)25, V(3, 4, 0).LengthSquared());
    }

    [Fact]
    public void Length_Narrow_IsCorrect()
    {
        Assert.Equal((Fix64)5, V(3, 4, 0).Length());
    }

    [Fact]
    public void LengthSquared_Narrow_OverflowsForLargeInputs()
    {
        var v = V(50000, 50000, 50000);
        Assert.Throws<OverflowException>(() => v.LengthSquared());
    }

    [Fact]
    public void LengthWide_WorksForLargeInputs()
    {
        Assert.Equal((Fix64)130000, V(30000, 40000, 120000).LengthWide());
    }

    [Fact]
    public void Dot_Narrow_IsCorrect()
    {
        Assert.Equal((Fix64)32, Fix64Vec3.Dot(V(1, 2, 3), V(4, 5, 6)));
    }

    [Fact]
    public void DotWide_AgreesWithNarrow_ForSmallInputs()
    {
        Fix64Wide w = Fix64Vec3.DotWide(V(1, 2, 3), V(4, 5, 6));
        Assert.Equal(((Fix64)32).RawValue, ((Fix64)w).RawValue);
    }

    [Fact]
    public void Cross_UnitX_Cross_UnitY_Equals_UnitZ_BitIdentical()
    {
        var result = Fix64Vec3.Cross(Fix64Vec3.UnitX, Fix64Vec3.UnitY);
        Assert.Equal(Fix64Vec3.UnitZ.X, result.X);
        Assert.Equal(Fix64Vec3.UnitZ.Y, result.Y);
        Assert.Equal(Fix64Vec3.UnitZ.Z, result.Z);
    }

    [Fact]
    public void Cross_AntiCommutative()
    {
        var a = V(1, 2, 3);
        var b = V(4, 5, 6);
        Assert.Equal(-Fix64Vec3.Cross(a, b), Fix64Vec3.Cross(b, a));
    }

    [Fact]
    public void Cross_WithSelf_IsZero()
    {
        var v = V(1, 2, 3);
        Assert.Equal(Fix64Vec3.Zero, Fix64Vec3.Cross(v, v));
    }

    [Fact]
    public void Normalize_ProducesUnitVector()
    {
        var n = V(1, 2, 2).Normalize();
        Assert.InRange((double)(n.Length() - Fix64.One), -1e-8, 1e-8);
    }

    [Fact]
    public void Normalize_ZeroVector_Throws()
    {
        Assert.Throws<DivideByZeroException>(() => Fix64Vec3.Zero.Normalize());
    }

    [Fact]
    public void Distance_IsCorrect()
    {
        Assert.Equal((Fix64)5, V(0, 0, 0).Distance(V(3, 4, 0)));
    }

    [Fact]
    public void DistanceWide_HandlesLargeSeparation()
    {
        Assert.Equal((Fix64)130000, V(0, 0, 0).DistanceWide(V(30000, 40000, 120000)));
    }

    [Fact]
    public void Min_Max_Clamp_ComponentWise()
    {
        Assert.Equal(V(1, 2, 1), Fix64Vec3.Min(V(1, 3, 1), V(5, 2, 4)));
        Assert.Equal(V(5, 3, 4), Fix64Vec3.Max(V(1, 3, 1), V(5, 2, 4)));
        Assert.Equal(V(2, 4, 2), Fix64Vec3.Clamp(V(0, 5, 2), V(2, 2, 2), V(4, 4, 4)));
    }

    [Fact]
    public void Lerp_InterpolatesBetweenEndpoints()
    {
        Assert.Equal(V(0, 0, 0), Fix64Vec3.Lerp(V(0, 0, 0), V(10, 10, 10), Fix64.Zero));
        Assert.Equal(V(10, 10, 10), Fix64Vec3.Lerp(V(0, 0, 0), V(10, 10, 10), Fix64.One));
        Assert.Equal(V(5, 5, 5), Fix64Vec3.Lerp(V(0, 0, 0), V(10, 10, 10), (Fix64)0.5m));
    }

    [Fact]
    public void Reflect_AcrossUpNormal_FlipsYComponent()
    {
        var r = Fix64Vec3.Reflect(V(1, -1, 1), V(0, 1, 0));
        Assert.Equal(V(1, 1, 1), r);
    }

    [Fact]
    public void Abs_MakesAllPositive()
    {
        Assert.Equal(V(1, 2, 3), V(-1, -2, -3).Abs());
    }

    [Fact]
    public void InteropRoundtrip_IntegerValues_BitIdentical()
    {
        var v = V(1, 2, 3);
        Assert.Equal(v, (Fix64Vec3)(Vector3)v);
    }

    [Fact]
    public void InteropFromFloat_NaN_Throws()
    {
        Assert.Throws<ArgumentException>(() => (Fix64Vec3)new Vector3(float.NaN, 0f, 0f));
    }

    [Fact]
    public void ToString_CustomFormat_IncludesAllComponents()
    {
        Assert.Equal("<1, 2, 3>", V(1, 2, 3).ToString());
    }

    [Fact]
    public void TryFormat_CharSpan_MatchesToString()
    {
        Span<char> buf = stackalloc char[64];
        Assert.True(V(1, 2, 3).TryFormat(buf, out int written, "G", CultureInfo.InvariantCulture));
        Assert.Equal("<1, 2, 3>", new string(buf.Slice(0, written)));
    }

    [Fact]
    public void GetHashCode_EqualValuesProduceSameHash()
    {
        Assert.Equal(V(1, 2, 3).GetHashCode(), V(1, 2, 3).GetHashCode());
    }
}
