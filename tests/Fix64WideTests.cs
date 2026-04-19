// submodules/BetterFixedMath.Net/tests/Fix64WideTests.cs
using System;
using Xunit;

namespace BetterFixedMath.Tests;

public class Fix64WideTests
{
    [Fact]
    public void ImplicitWiden_FromFix64_PreservesRawValue()
    {
        Fix64 v = (Fix64)3.14m;
        Fix64Wide w = v;
        Assert.Equal((Int128)v.RawValue, w.RawValue);
    }

    [Fact]
    public void NarrowChecked_WithinRange_PreservesRawValue()
    {
        Fix64 v = (Fix64)123.456m;
        Fix64Wide w = v;
        Fix64 back = w.ToFix64Checked();
        Assert.Equal(v.RawValue, back.RawValue);
    }

    [Fact]
    public void NarrowChecked_OutOfRange_Throws()
    {
        Fix64Wide tooBig = Fix64Wide.FromRaw((Int128)long.MaxValue + Int128.One);
        Assert.Throws<OverflowException>(() => tooBig.ToFix64Checked());

        Fix64Wide tooSmall = Fix64Wide.FromRaw((Int128)long.MinValue - Int128.One);
        Assert.Throws<OverflowException>(() => tooSmall.ToFix64Checked());
    }

    [Fact]
    public void NarrowSaturating_OutOfRange_ClampsAtFix64MinMax()
    {
        Fix64Wide tooBig = Fix64Wide.FromRaw((Int128)long.MaxValue + 1000);
        Assert.Equal(Fix64.MaxValue.RawValue, tooBig.ToFix64Saturating().RawValue);

        Fix64Wide tooSmall = Fix64Wide.FromRaw((Int128)long.MinValue - 1000);
        Assert.Equal(Fix64.MinValue.RawValue, tooSmall.ToFix64Saturating().RawValue);
    }

    [Fact]
    public void Addition_FarBeyondFix64Range_DoesNotOverflow()
    {
        // Each is ~2^62, sum is ~2^63, fits in Int128 comfortably
        Fix64Wide a = Fix64Wide.FromRaw(Int128.One << 100);
        Fix64Wide b = Fix64Wide.FromRaw(Int128.One << 100);
        Fix64Wide sum = a + b;
        Assert.Equal(Int128.One << 101, sum.RawValue);
    }

    [Fact]
    public void Multiplication_OfUnitOne_IsIdentity()
    {
        Fix64Wide one = Fix64Wide.One;
        Fix64Wide v = (Fix64)5.25m;
        Assert.Equal(v.RawValue, (one * v).RawValue);
        Assert.Equal(v.RawValue, (v * one).RawValue);
    }

    [Fact]
    public void Multiplication_MatchesFix64Multiplication_WithinRange()
    {
        Fix64 a = (Fix64)3.0m;
        Fix64 b = (Fix64)4.0m;
        Fix64Wide wa = a, wb = b;
        Fix64 product = (Fix64)(wa * wb);
        Assert.Equal((a * b).RawValue, product.RawValue);
    }

    [Theory]
    [InlineData(0.0)]
    [InlineData(1.0)]
    [InlineData(2.0)]
    [InlineData(4.0)]
    [InlineData(46340.0)]        // sqrt(Fix64.MaxValue) boundary
    [InlineData(100.5)]
    [InlineData(0.0000152587890625)]  // 2^-16
    public void Sqrt_OfSquare_RoundtripsBitIdentical(double d)
    {
        Fix64 v = (Fix64)(decimal)d;
        Fix64Wide squared = (Fix64Wide)v * (Fix64Wide)v;
        Fix64 root = Fix64Wide.Sqrt(squared);
        Assert.Equal(v.RawValue, root.RawValue);
    }

    [Fact]
    public void Sqrt_ExceedingFix64Range_Throws()
    {
        // Build a wide value whose sqrt is slightly above Fix64.MaxValue.
        // Fix64.MaxValue.RawValue == long.MaxValue ≈ 2^63 - 1.
        // A sqrt result of 2^63 requires sqrt_input = 2^126 (in Q31.32 squared = Q63.64, raw == 2^126 + fractional bits).
        // To trigger overflow, use an input that sqrt>s to (long.MaxValue + some).
        Fix64Wide tooLarge = Fix64Wide.FromRaw(Int128.One << 126);
        Assert.Throws<OverflowException>(() => Fix64Wide.Sqrt(tooLarge));
    }

    [Fact]
    public void Sqrt_OfNegative_Throws()
    {
        Fix64Wide negOne = (Fix64)(-1);
        Assert.Throws<ArgumentException>(() => Fix64Wide.Sqrt(negOne));
    }

    [Fact]
    public void ComparisonOperators_OrderCorrectly()
    {
        Fix64Wide a = (Fix64)1.0m;
        Fix64Wide b = (Fix64)2.0m;
        Assert.True(a < b); Assert.True(a <= b);
        Assert.True(b > a); Assert.True(b >= a);
        Assert.True(a == a); Assert.True(a != b);
    }

    [Fact]
    public void Negation_InvertsRawValue()
    {
        Fix64Wide a = (Fix64)3.14m;
        Fix64Wide neg = -a;
        Assert.Equal(-a.RawValue, neg.RawValue);
    }

    [Fact]
    public void Equals_ObjectOverload_RespectsType()
    {
        Fix64Wide a = (Fix64)3.0m;
        object boxedSame = (Fix64Wide)(Fix64)3.0m;
        object boxedOther = (Fix64Wide)(Fix64)4.0m;
        object differentType = "not a Fix64Wide";
        Assert.True(a.Equals(boxedSame));
        Assert.False(a.Equals(boxedOther));
        Assert.False(a.Equals(differentType));
    }

    [Fact]
    public void ToString_IntegerValue_FormatsCorrectly()
    {
        Fix64Wide w = (Fix64)42;
        Assert.StartsWith("42.", w.ToString());
    }

    [Fact]
    public void Subtraction_FarBeyondFix64Range_DoesNotOverflow()
    {
        // a - b where both are beyond Fix64 range; result stays in Int128.
        Fix64Wide a = Fix64Wide.FromRaw(Int128.One << 100);
        Fix64Wide b = Fix64Wide.FromRaw(Int128.One << 99);
        Fix64Wide diff = a - b;
        Assert.Equal(Int128.One << 99, diff.RawValue);
    }

    [Fact]
    public void CompareTo_OrdersCorrectly()
    {
        Fix64Wide a = (Fix64)1.0m;
        Fix64Wide b = (Fix64)2.0m;
        Assert.True(a.CompareTo(b) < 0);
        Assert.True(b.CompareTo(a) > 0);
        Assert.Equal(0, a.CompareTo(a));
    }

    [Fact]
    public void ToString_NegativeInteger_HasMinusSign()
    {
        Fix64Wide w = (Fix64)(-3);
        Assert.StartsWith("-3.", w.ToString());
    }

    [Fact]
    public void ToString_NegativeFractional_FormatsWithSignAndFraction()
    {
        Fix64Wide w = (Fix64)(-1.5m);
        Assert.Equal("-1.5000000000", w.ToString());
    }

    [Fact]
    public void ToString_Zero_FormatsAsZeroDecimal()
    {
        Fix64Wide w = Fix64Wide.Zero;
        Assert.Equal("0.0000000000", w.ToString());
    }
}
