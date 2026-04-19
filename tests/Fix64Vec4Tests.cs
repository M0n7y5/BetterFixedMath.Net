// submodules/BetterFixedMath.Net/tests/Fix64Vec4Tests.cs
using System;
using System.Globalization;
using System.Numerics;
using Xunit;

namespace BetterFixedMath.Tests;

public class Fix64Vec4Tests
{
    private static Fix64Vec4 V(double x, double y, double z, double w)
        => new((Fix64)(decimal)x, (Fix64)(decimal)y, (Fix64)(decimal)z, (Fix64)(decimal)w);

    [Fact]
    public void Constants_HaveExpectedValues()
    {
        Assert.Equal(Fix64Vec4.Zero, V(0, 0, 0, 0));
        Assert.Equal(Fix64Vec4.One, V(1, 1, 1, 1));
        Assert.Equal(V(1, 0, 0, 0), Fix64Vec4.UnitX);
        Assert.Equal(V(0, 0, 0, 1), Fix64Vec4.UnitW);
    }

    [Fact]
    public void ConstructFromVec3AndW_SetsComponents()
    {
        var v = new Fix64Vec4(new Fix64Vec3((Fix64)1, (Fix64)2, (Fix64)3), (Fix64)4);
        Assert.Equal(V(1, 2, 3, 4), v);
    }

    [Fact]
    public void Addition_Subtraction_Negation_ComponentWise()
    {
        Assert.Equal(V(6, 8, 10, 12), V(1, 2, 3, 4) + V(5, 6, 7, 8));
        Assert.Equal(V(-4, -4, -4, -4), V(1, 2, 3, 4) - V(5, 6, 7, 8));
        Assert.Equal(V(-1, -2, -3, -4), -V(1, 2, 3, 4));
    }

    [Fact]
    public void Multiplication_Division_ComponentWise_AndScalar()
    {
        Assert.Equal(V(5, 12, 21, 32), V(1, 2, 3, 4) * V(5, 6, 7, 8));
        Assert.Equal(V(2, 4, 6, 8), V(1, 2, 3, 4) * (Fix64)2);
        Assert.Equal(V(2, 4, 6, 8), (Fix64)2 * V(1, 2, 3, 4));
        Assert.Equal(V(0.5, 1, 1.5, 2), V(1, 2, 3, 4) / (Fix64)2);
    }

    [Fact]
    public void Equality_IsComponentWise()
    {
        Assert.True(V(1, 2, 3, 4) == V(1, 2, 3, 4));
        Assert.True(V(1, 2, 3, 4) != V(1, 2, 3, 5));
    }

    [Fact]
    public void LengthSquared_IsCorrect()
    {
        // 1² + 2² + 2² + 0² = 9, length = 3
        Assert.Equal((Fix64)9, V(1, 2, 2, 0).LengthSquared());
        Assert.Equal((Fix64)3, V(1, 2, 2, 0).Length());
    }

    [Fact]
    public void LengthWide_WorksForLargeInputs()
    {
        // (60000, 80000, 0, 0) length = 100000
        Assert.Equal((Fix64)100000, V(60000, 80000, 0, 0).LengthWide());
    }

    [Fact]
    public void Dot_IsCorrect()
    {
        // 1*5 + 2*6 + 3*7 + 4*8 = 70
        Assert.Equal((Fix64)70, Fix64Vec4.Dot(V(1, 2, 3, 4), V(5, 6, 7, 8)));
    }

    [Fact]
    public void Normalize_ProducesUnitVector()
    {
        var n = V(1, 2, 2, 0).Normalize();    // length = 3
        Assert.InRange((double)(n.Length() - Fix64.One), -1e-8, 1e-8);
    }

    [Fact]
    public void Normalize_Zero_Throws()
    {
        Assert.Throws<DivideByZeroException>(() => Fix64Vec4.Zero.Normalize());
    }

    [Fact]
    public void Min_Max_Clamp_ComponentWise()
    {
        Assert.Equal(V(1, 2, 1, 0), Fix64Vec4.Min(V(1, 3, 1, 0), V(5, 2, 4, 7)));
        Assert.Equal(V(5, 3, 4, 7), Fix64Vec4.Max(V(1, 3, 1, 0), V(5, 2, 4, 7)));
    }

    [Fact]
    public void Lerp_AtBoundaries_IsExact()
    {
        Assert.Equal(V(0, 0, 0, 0), Fix64Vec4.Lerp(V(0, 0, 0, 0), V(10, 10, 10, 10), Fix64.Zero));
        Assert.Equal(V(10, 10, 10, 10), Fix64Vec4.Lerp(V(0, 0, 0, 0), V(10, 10, 10, 10), Fix64.One));
    }

    [Fact]
    public void InteropRoundtrip_IntegerValues_BitIdentical()
    {
        var v = V(1, 2, 3, 4);
        Assert.Equal(v, (Fix64Vec4)(Vector4)v);
    }

    [Fact]
    public void InteropFromFloat_NaN_Throws()
    {
        Assert.Throws<ArgumentException>(() => (Fix64Vec4)new Vector4(float.NaN, 0f, 0f, 0f));
    }

    [Fact]
    public void ToString_IncludesAllFourComponents()
    {
        Assert.Equal("<1, 2, 3, 4>", V(1, 2, 3, 4).ToString());
    }

    [Fact]
    public void TryFormat_CharSpan_MatchesToString()
    {
        Span<char> buf = stackalloc char[64];
        Assert.True(V(1, 2, 3, 4).TryFormat(buf, out int written, "G", CultureInfo.InvariantCulture));
        Assert.Equal("<1, 2, 3, 4>", new string(buf.Slice(0, written)));
    }
}
