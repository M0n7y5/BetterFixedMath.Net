// submodules/BetterFixedMath.Net/tests/Fix64Vec2Tests.cs
using System;
using System.Globalization;
using System.Numerics;
using Xunit;

namespace BetterFixedMath.Tests;

public class Fix64Vec2Tests
{
    private static Fix64Vec2 V(double x, double y) => new((Fix64)(decimal)x, (Fix64)(decimal)y);

    [Fact]
    public void Constants_HaveExpectedValues()
    {
        Assert.Equal(Fix64.Zero, Fix64Vec2.Zero.X);
        Assert.Equal(Fix64.Zero, Fix64Vec2.Zero.Y);
        Assert.Equal(Fix64.One, Fix64Vec2.One.X);
        Assert.Equal(Fix64.One, Fix64Vec2.UnitX.X);
        Assert.Equal(Fix64.Zero, Fix64Vec2.UnitX.Y);
        Assert.Equal(Fix64.One, Fix64Vec2.UnitY.Y);
    }

    [Fact]
    public void Splat_SetsBothComponents()
    {
        var v = new Fix64Vec2((Fix64)5);
        Assert.Equal((Fix64)5, v.X);
        Assert.Equal((Fix64)5, v.Y);
    }

    [Fact]
    public void Addition_AddsComponentWise()
    {
        Assert.Equal(V(4, 6), V(1, 2) + V(3, 4));
    }

    [Fact]
    public void Subtraction_SubtractsComponentWise()
    {
        Assert.Equal(V(-2, -2), V(1, 2) - V(3, 4));
    }

    [Fact]
    public void MultiplicationVecVec_ComponentWise()
    {
        Assert.Equal(V(3, 8), V(1, 2) * V(3, 4));
    }

    [Fact]
    public void MultiplicationVecScalar_BothDirections()
    {
        Assert.Equal(V(2, 4), V(1, 2) * (Fix64)2);
        Assert.Equal(V(2, 4), (Fix64)2 * V(1, 2));
    }

    [Fact]
    public void Division_ComponentWise()
    {
        Assert.Equal(V(2, 2), V(4, 8) / V(2, 4));
        Assert.Equal(V(2, 4), V(4, 8) / (Fix64)2);
    }

    [Fact]
    public void UnaryMinus_NegatesBothComponents()
    {
        Assert.Equal(V(-1, -2), -V(1, 2));
    }

    [Fact]
    public void Equality_IsComponentWise()
    {
        Assert.True(V(1, 2) == V(1, 2));
        Assert.False(V(1, 2) == V(1, 3));
        Assert.True(V(1, 2) != V(2, 2));
    }

    [Fact]
    public void LengthSquared_Narrow_IsCorrect()
    {
        // |(3, 4)|² = 25
        Assert.Equal((Fix64)25, V(3, 4).LengthSquared());
    }

    [Fact]
    public void Length_Narrow_IsCorrect()
    {
        // |(3, 4)| = 5 (exact)
        Assert.Equal((Fix64)5, V(3, 4).Length());
    }

    [Fact]
    public void LengthSquared_Narrow_Overflows_WhenLarge()
    {
        // Component squared overflows Fix64 above ~46340
        var v = V(50000, 50000);
        Assert.Throws<OverflowException>(() => v.LengthSquared());
    }

    [Fact]
    public void LengthSquaredWide_DoesNotOverflow_ForLargeInputs()
    {
        var v = V(50000, 50000);
        Fix64Wide lsq = v.LengthSquaredWide();
        // 50000² + 50000² = 5e9 (fits in Fix64Wide comfortably)
        Assert.True(lsq > (Fix64Wide)(Fix64)0);
    }

    [Fact]
    public void LengthWide_ComputesCorrectValue_BeyondNarrowRange()
    {
        var v = V(60000, 80000);
        // |v| = sqrt(60000² + 80000²) = 100000
        Fix64 len = v.LengthWide();
        Assert.Equal((Fix64)100000, len);
    }

    [Fact]
    public void Normalize_UsesWideInternally_ProducesUnitVector()
    {
        var v = V(60000, 80000);
        var n = v.Normalize();
        // Length of (0.6, 0.8) = 1 (within 2 ULP)
        Assert.InRange((double)(n.Length() - Fix64.One), -1e-8, 1e-8);
    }

    [Fact]
    public void Normalize_ZeroVector_Throws()
    {
        Assert.Throws<DivideByZeroException>(() => Fix64Vec2.Zero.Normalize());
    }

    [Fact]
    public void Dot_Narrow_IsCorrect()
    {
        Assert.Equal((Fix64)11, Fix64Vec2.Dot(V(1, 2), V(3, 4)));
    }

    [Fact]
    public void DotWide_AgreesWithDot_ForSmallInputs()
    {
        Fix64Wide w = Fix64Vec2.DotWide(V(1, 2), V(3, 4));
        Assert.Equal(((Fix64)11).RawValue, ((Fix64)w).RawValue);
    }

    [Fact]
    public void Distance_IsCorrect()
    {
        Assert.Equal((Fix64)5, V(0, 0).Distance(V(3, 4)));
    }

    [Fact]
    public void DistanceWide_HandlesLargeSeparation()
    {
        var a = V(0, 0);
        var b = V(60000, 80000);
        Assert.Equal((Fix64)100000, a.DistanceWide(b));
    }

    [Fact]
    public void Min_Max_Clamp_ComponentWise()
    {
        Assert.Equal(V(1, 1), Fix64Vec2.Min(V(1, 2), V(2, 1)));
        Assert.Equal(V(2, 2), Fix64Vec2.Max(V(1, 2), V(2, 1)));
        Assert.Equal(V(1, 1), Fix64Vec2.Clamp(V(0, 0), V(1, 1), V(2, 2)));
    }

    [Fact]
    public void Lerp_InterpolatesBetweenEndpoints()
    {
        Assert.Equal(V(0, 0), Fix64Vec2.Lerp(V(0, 0), V(10, 10), Fix64.Zero));
        Assert.Equal(V(10, 10), Fix64Vec2.Lerp(V(0, 0), V(10, 10), Fix64.One));
        Assert.Equal(V(5, 5), Fix64Vec2.Lerp(V(0, 0), V(10, 10), (Fix64)0.5m));
    }

    [Fact]
    public void Reflect_AcrossHorizontalFloor_FlipsY()
    {
        var v = V(1, -1);         // incoming
        var n = V(0, 1);          // normal pointing up
        var r = Fix64Vec2.Reflect(v, n);
        Assert.Equal(V(1, 1), r);
    }

    [Fact]
    public void Abs_MakesAllPositive()
    {
        Assert.Equal(V(3, 4), V(-3, -4).Abs());
    }

    [Fact]
    public void InteropRoundtrip_IntegerValues_BitIdentical()
    {
        var original = V(1, 2);
        var asFloat = (Vector2)original;
        var back = (Fix64Vec2)asFloat;
        Assert.Equal(original, back);
    }

    [Fact]
    public void InteropRoundtrip_FloatToFixToFloat_IsClose()
    {
        var original = new Vector2(3.14f, 2.71f);
        var asFix = (Fix64Vec2)original;
        var back = (Vector2)asFix;
        Assert.InRange(back.X - original.X, -1e-6f, 1e-6f);
        Assert.InRange(back.Y - original.Y, -1e-6f, 1e-6f);
    }

    [Fact]
    public void InteropFromFloat_NaN_Throws()
    {
        Assert.Throws<ArgumentException>(() => (Fix64Vec2)new Vector2(float.NaN, 0f));
    }

    [Fact]
    public void InteropFromFloat_Infinity_Throws()
    {
        Assert.Throws<ArgumentException>(() => (Fix64Vec2)new Vector2(float.PositiveInfinity, 0f));
    }

    [Fact]
    public void ToString_DefaultFormat_ProducesReadableOutput()
    {
        Assert.Equal("<1, 2>", V(1, 2).ToString());
    }

    [Fact]
    public void ToString_CustomFormatAndCulture_PropagatesToComponents()
    {
        var s = V(1.5, 2.25).ToString("F2", CultureInfo.InvariantCulture);
        Assert.Contains("1.50", s);
        Assert.Contains("2.25", s);
    }

    [Fact]
    public void TryFormat_CharSpan_MatchesToString()
    {
        Span<char> buf = stackalloc char[64];
        Assert.True(V(1, 2).TryFormat(buf, out int written, "G", CultureInfo.InvariantCulture));
        Assert.Equal(V(1, 2).ToString("G", CultureInfo.InvariantCulture), new string(buf.Slice(0, written)));
    }

    [Fact]
    public void TryFormat_ByteSpan_MatchesUtf8Encoded()
    {
        Span<byte> buf = stackalloc byte[64];
        Assert.True(V(1, 2).TryFormat(buf, out int written, "G", CultureInfo.InvariantCulture));
        var expected = System.Text.Encoding.UTF8.GetBytes(V(1, 2).ToString("G", CultureInfo.InvariantCulture));
        Assert.Equal(expected, buf.Slice(0, written).ToArray());
    }

    [Fact]
    public void GetHashCode_EqualValuesProduceSameHash()
    {
        Assert.Equal(V(1, 2).GetHashCode(), V(1, 2).GetHashCode());
    }
}
