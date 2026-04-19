// submodules/BetterFixedMath.Net/tests/Fix64GenericMathTests.cs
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
}
