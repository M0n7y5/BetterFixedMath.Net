using Xunit;
using BetterFixedMath;

namespace BetterFixedMath.Tests;

public class Fix64MathTests
{
	private static Fix64 F(double value) => (Fix64)value;
	private static Fix64 Fraw(long raw) => Fix64.FromRaw(raw);

	[Fact]
	public void Min_Equal_ReturnsEither()
	{
		Assert.Equal(F(3), Fix64.Min(F(3), F(3)));
	}

	[Theory]
	[InlineData(3.0, 5.0, 3.0)]
	[InlineData(5.0, 3.0, 3.0)]
	[InlineData(-5.0, 3.0, -5.0)]
	public void Min_ReturnsSmaller(double a, double b, double expected)
	{
		Assert.Equal(F(expected), Fix64.Min(F(a), F(b)));
	}

	[Fact]
	public void Min_WithExtremes_Works()
	{
		Assert.Equal(Fix64.MinValue, Fix64.Min(Fix64.MinValue, Fix64.MaxValue));
	}

	[Theory]
	[InlineData(3.0, 5.0, 5.0)]
	[InlineData(5.0, 3.0, 5.0)]
	[InlineData(-5.0, 3.0, 3.0)]
	public void Max_ReturnsLarger(double a, double b, double expected)
	{
		Assert.Equal(F(expected), Fix64.Max(F(a), F(b)));
	}

	[Fact]
	public void Max_WithExtremes_Works()
	{
		Assert.Equal(Fix64.MaxValue, Fix64.Max(Fix64.MinValue, Fix64.MaxValue));
	}
}
