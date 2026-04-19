// submodules/BetterFixedMath.Net/tests/Fix64GenericMathTests.cs
using System;
using System.Numerics;
using Xunit;

namespace BetterFixedMath.Tests;

public class Fix64GenericMathTests
{
	// Generic helper that exercises INumberBase<T> dispatch.
	private static bool IsZeroVia<T>(T x) where T : INumberBase<T> => T.IsZero(x);
	private static bool IsNegativeVia<T>(T x) where T : INumberBase<T> => T.IsNegative(x);
	private static bool IsPositiveVia<T>(T x) where T : INumberBase<T> => T.IsPositive(x);
	private static bool IsIntegerVia<T>(T x) where T : INumberBase<T> => T.IsInteger(x);
	private static bool IsEvenIntegerVia<T>(T x) where T : INumberBase<T> => T.IsEvenInteger(x);
	private static bool IsOddIntegerVia<T>(T x) where T : INumberBase<T> => T.IsOddInteger(x);
	private static T AbsVia<T>(T x) where T : INumberBase<T> => T.Abs(x);
	private static T OneVia<T>() where T : INumberBase<T> => T.One;
	private static T ZeroVia<T>() where T : INumberBase<T> => T.Zero;

	[Fact]
	public void IsZero_TrueOnZero_FalseOtherwise()
	{
		Assert.True(IsZeroVia(Fix64.Zero));
		Assert.False(IsZeroVia(Fix64.One));
		Assert.False(IsZeroVia(-Fix64.One));
	}

	[Fact]
	public void IsNegative_FollowsRawValueSign()
	{
		Assert.False(IsNegativeVia(Fix64.Zero));
		Assert.False(IsNegativeVia(Fix64.One));
		Assert.True(IsNegativeVia(-Fix64.One));
		Assert.True(IsNegativeVia(Fix64.MinValue));
	}

	[Fact]
	public void IsPositive_FollowsRawValueSign()
	{
		Assert.False(IsPositiveVia(Fix64.Zero));
		Assert.True(IsPositiveVia(Fix64.One));
		Assert.False(IsPositiveVia(-Fix64.One));
		Assert.True(IsPositiveVia(Fix64.MaxValue));
	}

	[Fact]
	public void IsInteger_TrueWhenFractionalPartZero()
	{
		Assert.True(IsIntegerVia(Fix64.Zero));
		Assert.True(IsIntegerVia(Fix64.One));
		Assert.True(IsIntegerVia((Fix64)42));
		Assert.True(IsIntegerVia((Fix64)(-7)));
		Assert.False(IsIntegerVia((Fix64)0.5m));
		Assert.False(IsIntegerVia(Fix64.PiOver2));
	}

	[Fact]
	public void IsEvenInteger_TrueOnlyForEvenIntegers()
	{
		Assert.True(IsEvenIntegerVia(Fix64.Zero));
		Assert.False(IsEvenIntegerVia(Fix64.One));
		Assert.True(IsEvenIntegerVia((Fix64)2));
		Assert.False(IsEvenIntegerVia((Fix64)3));
		Assert.False(IsEvenIntegerVia((Fix64)0.5m));
	}

	[Fact]
	public void IsOddInteger_TrueOnlyForOddIntegers()
	{
		Assert.False(IsOddIntegerVia(Fix64.Zero));
		Assert.True(IsOddIntegerVia(Fix64.One));
		Assert.False(IsOddIntegerVia((Fix64)2));
		Assert.True(IsOddIntegerVia((Fix64)3));
		Assert.False(IsOddIntegerVia((Fix64)0.5m));
	}

	[Fact]
	public void Abs_ReturnsAbsoluteValue()
	{
		Assert.Equal(Fix64.Zero, AbsVia(Fix64.Zero));
		Assert.Equal(Fix64.One, AbsVia(Fix64.One));
		Assert.Equal(Fix64.One, AbsVia(-Fix64.One));
		Assert.Equal(Fix64.MaxValue, AbsVia(Fix64.MinValue)); // Fix64.Abs special-cases MinValue
	}

	[Fact]
	public void One_And_Zero_DispatchToConstants()
	{
		Assert.Equal(Fix64.One, OneVia<Fix64>());
		Assert.Equal(Fix64.Zero, ZeroVia<Fix64>());
	}

	private static T MaxVia<T>(T x, T y) where T : INumber<T> => T.Max(x, y);
	private static T MinVia<T>(T x, T y) where T : INumber<T> => T.Min(x, y);
	private static T ClampVia<T>(T x, T lo, T hi) where T : INumber<T> => T.Clamp(x, lo, hi);
	private static T CopySignVia<T>(T x, T s) where T : INumber<T> => T.CopySign(x, s);
	private static int SignVia<T>(T x) where T : INumber<T> => T.Sign(x);
	private static T NegativeOneVia<T>() where T : ISignedNumber<T> => T.NegativeOne;

	[Fact]
	public void Max_ReturnsLarger()
	{
		Assert.Equal((Fix64)5, MaxVia((Fix64)3, (Fix64)5));
		Assert.Equal((Fix64)5, MaxVia((Fix64)5, (Fix64)3));
	}

	[Fact]
	public void Min_ReturnsSmaller()
	{
		Assert.Equal((Fix64)3, MinVia((Fix64)3, (Fix64)5));
	}

	[Fact]
	public void Clamp_BoundsValue()
	{
		Assert.Equal((Fix64)5, ClampVia((Fix64)10, Fix64.Zero, (Fix64)5));
		Assert.Equal(Fix64.Zero, ClampVia(-Fix64.One, Fix64.Zero, (Fix64)5));
		Assert.Equal((Fix64)3, ClampVia((Fix64)3, Fix64.Zero, (Fix64)5));
	}

	[Fact]
	public void CopySign_AppliesSignOfSecondArg()
	{
		Assert.Equal((Fix64)(-3), CopySignVia((Fix64)3, -Fix64.One));
		Assert.Equal((Fix64)3, CopySignVia(-(Fix64)3, Fix64.One));
	}

	[Fact]
	public void Sign_RoutesToFix64Sign()
	{
		Assert.Equal(0, SignVia(Fix64.Zero));
		Assert.Equal(1, SignVia(Fix64.One));
		Assert.Equal(-1, SignVia(-Fix64.One));
	}

	[Fact]
	public void NegativeOne_EqualsMinusOne()
	{
		Assert.Equal(-Fix64.One, NegativeOneVia<Fix64>());
	}

	private static T AddVia<T>(T a, T b) where T : IAdditionOperators<T, T, T> => a + b;
	private static T SubVia<T>(T a, T b) where T : ISubtractionOperators<T, T, T> => a - b;
	private static T MulVia<T>(T a, T b) where T : IMultiplyOperators<T, T, T> => a * b;
	private static T DivVia<T>(T a, T b) where T : IDivisionOperators<T, T, T> => a / b;
	private static T NegVia<T>(T a) where T : IUnaryNegationOperators<T, T> => -a;
	private static T IncVia<T>(T a) where T : IIncrementOperators<T> => ++a;
	private static T DecVia<T>(T a) where T : IDecrementOperators<T> => --a;

	[Fact]
	public void Operators_DispatchViaInterface()
	{
		Assert.Equal((Fix64)5, AddVia((Fix64)2, (Fix64)3));
		Assert.Equal((Fix64)(-1), SubVia((Fix64)2, (Fix64)3));
		Assert.Equal((Fix64)6, MulVia((Fix64)2, (Fix64)3));
		Assert.Equal((Fix64)2, DivVia((Fix64)6, (Fix64)3));
		Assert.Equal((Fix64)(-2), NegVia((Fix64)2));
		Assert.Equal((Fix64)3, IncVia((Fix64)2));
		Assert.Equal((Fix64)1, DecVia((Fix64)2));
	}

	[Fact]
	public void TryConvertFrom_Int_Roundtrips()
	{
		Assert.True(Fix64.TryConvertFromIntForTest(42, out var result));
		Assert.Equal((Fix64)42, result);
	}

	[Fact]
	public void TryConvertFrom_Double_Roundtrips()
	{
		Assert.True(Fix64.TryConvertFromDoubleForTest(3.14159, out var result));
		// Lossy via double; just check we got a near value
		Assert.True(Math.Abs((double)result - 3.14159) < 1e-6);
	}

	[Fact]
	public void TryConvertTo_Int_Roundtrips()
	{
		Assert.True(Fix64.TryConvertToIntForTest((Fix64)42, out var result));
		Assert.Equal(42, result);
	}

	[Fact]
	public void TryConvertTo_Double_Roundtrips()
	{
		Assert.True(Fix64.TryConvertToDoubleForTest((Fix64)3.14m, out var result));
		Assert.True(Math.Abs(result - 3.14) < 1e-6);
	}

	[Fact]
	public void TryConvertFrom_DoubleOverflow_Saturating_ClampsToBounds()
	{
		Assert.True(Fix64.TryConvertFromDoubleForTest(1e20, out var hi));
		Assert.Equal(Fix64.MaxValue, hi);
		Assert.True(Fix64.TryConvertFromDoubleForTest(-1e20, out var lo));
		Assert.Equal(Fix64.MinValue, lo);
	}

	[Fact]
	public void TryConvertFrom_DoubleOverflow_Checked_Throws()
	{
		Assert.Throws<OverflowException>(
			() => Fix64.TryConvertFromDoubleCheckedForTest(1e20, out _));
		Assert.Throws<OverflowException>(
			() => Fix64.TryConvertFromDoubleCheckedForTest(-1e20, out _));
	}
}
