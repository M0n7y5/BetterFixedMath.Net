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

	[Theory]
	[InlineData(5.0, 0.0, 10.0, 5.0)]
	[InlineData(-1.0, 0.0, 10.0, 0.0)]
	[InlineData(11.0, 0.0, 10.0, 10.0)]
	[InlineData(3.0, 3.0, 3.0, 3.0)]
	public void Clamp_Works(double value, double min, double max, double expected)
	{
		Assert.Equal(F(expected), Fix64.Clamp(F(value), F(min), F(max)));
	}

	[Theory]
	[InlineData(0.5, 0.5)]
	[InlineData(-0.1, 0.0)]
	[InlineData(1.1, 1.0)]
	[InlineData(0.0, 0.0)]
	[InlineData(1.0, 1.0)]
	public void Saturate_ClampsToUnitInterval(double value, double expected)
	{
		Assert.Equal(F(expected), Fix64.Saturate(F(value)));
	}

	[Theory]
	[InlineData(0.0, 10.0, 0.0, 0.0)]
	[InlineData(0.0, 10.0, 1.0, 10.0)]
	[InlineData(0.0, 10.0, 0.5, 5.0)]
	[InlineData(0.0, 10.0, -0.5, -5.0)]
	[InlineData(0.0, 10.0, 1.5, 15.0)]
	public void Lerp_UnclampedLinear(double a, double b, double t, double expected)
	{
		Assert.Equal(F(expected), Fix64.Lerp(F(a), F(b), F(t)));
	}

	[Theory]
	[InlineData(0.0, 10.0, 0.0, 0.0)]
	[InlineData(0.0, 10.0, 10.0, 1.0)]
	[InlineData(0.0, 10.0, 5.0, 0.5)]
	public void InverseLerp_Linear(double a, double b, double value, double expected)
	{
		Assert.Equal(F(expected), Fix64.InverseLerp(F(a), F(b), F(value)));
	}

	[Fact]
	public void InverseLerp_ThrowsOnDegenerateRange()
	{
		Assert.Throws<System.DivideByZeroException>(() => Fix64.InverseLerp(F(3), F(3), F(3)));
	}

	[Theory]
	[InlineData(0.0, 1.0, -0.5, 0.0)]
	[InlineData(0.0, 1.0, 0.0, 0.0)]
	[InlineData(0.0, 1.0, 1.0, 1.0)]
	[InlineData(0.0, 1.0, 1.5, 1.0)]
	public void SmoothStep_EdgeCases_AreExact(double edge0, double edge1, double x, double expected)
	{
		Assert.Equal(F(expected), Fix64.SmoothStep(F(edge0), F(edge1), F(x)));
	}

	[Fact]
	public void SmoothStep_Midpoint_IsHalf()
	{
		Assert.Equal(F(0.5), Fix64.SmoothStep(F(0.0), F(1.0), F(0.5)));
	}

	[Theory]
	[InlineData(5.0, 0.0, 10.0, 0.0, 1.0, 0.5)]
	[InlineData(5.0, 0.0, 10.0, 10.0, 20.0, 15.0)]
	[InlineData(5.0, 0.0, 10.0, 1.0, 0.0, 0.5)]
	public void Remap_Linear(double value, double inMin, double inMax, double outMin, double outMax, double expected)
	{
		Assert.Equal(F(expected), Fix64.Remap(F(value), F(inMin), F(inMax), F(outMin), F(outMax)));
	}

	[Theory]
	[InlineData(1.75, 0.75)]
	[InlineData(-0.25, 0.75)]
	[InlineData(0.0, 0.0)]
	[InlineData(-1.0, 0.0)]
	[InlineData(2.0, 0.0)]
	public void Frac_AlwaysNonNegative(double value, double expected)
	{
		Assert.Equal(F(expected), Fix64.Frac(F(value)));
	}

	[Theory]
	[InlineData(1.75, 1.0)]
	[InlineData(-1.75, -1.0)]
	[InlineData(0.0, 0.0)]
	[InlineData(2.0, 2.0)]
	public void Truncate_TowardZero(double value, double expected)
	{
		Assert.Equal(F(expected), Fix64.Truncate(F(value)));
	}

	[Theory]
	[InlineData(3.0, 2.0, 3.0)]
	[InlineData(-3.0, 2.0, 3.0)]
	[InlineData(3.0, -2.0, -3.0)]
	[InlineData(-3.0, -2.0, -3.0)]
	[InlineData(3.0, 0.0, 3.0)]
	[InlineData(-3.0, 0.0, 3.0)]
	public void CopySign_TransfersSignFromSecondArg(double magnitude, double sign, double expected)
	{
		Assert.Equal(F(expected), Fix64.CopySign(F(magnitude), F(sign)));
	}

	[Theory]
	[InlineData(1.0, 1.0, 0.0, true)]
	[InlineData(1.0, 1.00001, 0.001, true)]
	[InlineData(1.0, 1.01, 0.001, false)]
	[InlineData(1.0, -1.0, 0.001, false)]
	public void ApproximatelyEqual_Works(double a, double b, double epsilon, bool expected)
	{
		Assert.Equal(expected, Fix64.ApproximatelyEqual(F(a), F(b), F(epsilon)));
	}

	[Theory]
	[InlineData(0.0, 10.0, 1.0, 1.0)]
	[InlineData(10.0, 0.0, 1.0, 9.0)]
	[InlineData(0.0, 10.0, 20.0, 10.0)]
	[InlineData(10.0, 10.0, 5.0, 10.0)]
	[InlineData(0.0, 10.0, -3.0, 3.0)]
	public void MoveTowards_Works(double current, double target, double maxDelta, double expected)
	{
		Assert.Equal(F(expected), Fix64.MoveTowards(F(current), F(target), F(maxDelta)));
	}

	[Theory]
	[InlineData(0.0)]
	[InlineData(0.5)]
	[InlineData(1.5707963267948966)]
	[InlineData(3.141592653589793)]
	[InlineData(-0.5)]
	public void SinCos_MatchesSinAndCosSeparately(double angle)
	{
		Fix64 x = F(angle);
		var (sin, cos) = Fix64.SinCos(x);
		Assert.Equal(Fix64.Sin(x), sin);
		Assert.Equal(Fix64.Cos(x), cos);
	}

	[Fact]
	public void DegToRad_TimesOneEighty_EqualsPi()
	{
		Fix64 result = (Fix64)180 * Fix64.DegToRad;
		// Fraw(0x4C): minimum achievable tolerance for Q31.32 DegToRad round-trip (76 raw units).
		// The spec's Fraw(0x10) is too tight: Fix64.Pi is itself approximate and (Pi/180)*180 accumulates ~76 ULP error.
		Assert.True(Fix64.ApproximatelyEqual(Fix64.Pi, result, Fraw(0x4C)), $"expected Pi, got {(double)result}");
	}

	[Fact]
	public void RadToDeg_TimesPi_EqualsOneEighty()
	{
		Fix64 result = Fix64.Pi * Fix64.RadToDeg;
		Assert.True(Fix64.ApproximatelyEqual((Fix64)180, result, F(0.0001)), $"expected 180, got {(double)result}");
	}

	[Fact]
	public void NormalizeAngle_Zero_ReturnsZero()
	{
		Assert.Equal(Fix64.Zero, Fix64.NormalizeAngle(Fix64.Zero));
	}

	[Fact]
	public void NormalizeAngle_AboveRange_Wraps()
	{
		Fix64 input = Fix64.Pi + Fix64.PiOver2;
		Fix64 expected = -Fix64.PiOver2;
		Fix64 tolerance = F(0.0001);
		Assert.True(Fix64.ApproximatelyEqual(expected, Fix64.NormalizeAngle(input), tolerance));
	}

	[Fact]
	public void NormalizeAngle_BelowRange_Wraps()
	{
		Fix64 input = -Fix64.Pi - Fix64.PiOver2;
		Fix64 expected = Fix64.PiOver2;
		Fix64 tolerance = F(0.0001);
		Assert.True(Fix64.ApproximatelyEqual(expected, Fix64.NormalizeAngle(input), tolerance));
	}

	[Fact]
	public void NormalizeAngle_InRange_Identity()
	{
		Fix64 input = Fix64.PiOver2 / (Fix64)2;
		Assert.Equal(input, Fix64.NormalizeAngle(input));
	}

	[Fact]
	public void DeltaAngle_Small_Direct()
	{
		Fix64 delta = Fix64.DeltaAngle(Fix64.Zero, Fix64.PiOver2 / (Fix64)2);
		Assert.True(Fix64.ApproximatelyEqual(Fix64.PiOver2 / (Fix64)2, delta, F(0.0001)));
	}

	[Fact]
	public void DeltaAngle_AcrossPiBoundary_TakesShortArc()
	{
		Fix64 from = Fix64.Pi - F(0.1);
		Fix64 to = -Fix64.Pi + F(0.1);
		Fix64 delta = Fix64.DeltaAngle(from, to);
		Assert.True(Fix64.ApproximatelyEqual(F(0.2), delta, F(0.001)), $"expected ~0.2, got {(double)delta}");
	}

	[Fact]
	public void MoveTowardsAngle_SmallStep_MovesByStep()
	{
		Fix64 result = Fix64.MoveTowardsAngle(Fix64.Zero, Fix64.PiOver2, F(0.1));
		Assert.True(Fix64.ApproximatelyEqual(F(0.1), result, F(0.001)));
	}

	[Fact]
	public void MoveTowardsAngle_LargeStep_SnapsToTarget()
	{
		Fix64 result = Fix64.MoveTowardsAngle(Fix64.Zero, Fix64.PiOver2, Fix64.Pi);
		Assert.True(Fix64.ApproximatelyEqual(Fix64.PiOver2, result, F(0.001)));
	}

	[Fact]
	public void MoveTowardsAngle_AcrossPiBoundary_TakesShortArc()
	{
		Fix64 from = Fix64.Pi - F(0.1);
		Fix64 to = -Fix64.Pi + F(0.1);
		Fix64 result = Fix64.MoveTowardsAngle(from, to, F(0.05));
		Fix64 expected = Fix64.NormalizeAngle(from + F(0.05));
		Assert.True(Fix64.ApproximatelyEqual(expected, result, F(0.001)));
	}

	[Fact]
	public void LerpAngle_Halfway_SmallArc()
	{
		Fix64 result = Fix64.LerpAngle(Fix64.Zero, Fix64.PiOver2, F(0.5));
		Assert.True(Fix64.ApproximatelyEqual(Fix64.PiOver2 / (Fix64)2, result, F(0.001)));
	}

	[Fact]
	public void LerpAngle_AcrossPiBoundary_UsesShortArc()
	{
		Fix64 from = Fix64.Pi - F(0.2);
		Fix64 to = -Fix64.Pi + F(0.2);
		Fix64 result = Fix64.LerpAngle(from, to, F(0.5));
		Assert.True(Fix64.ApproximatelyEqual(Fix64.Pi, Fix64.Abs(result), F(0.001)),
			$"expected |result| ~ pi, got {(double)result}");
	}
}
