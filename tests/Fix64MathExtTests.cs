using System;
using Xunit;
using BetterFixedMath;

namespace BetterFixedMath.Tests;

public class Fix64MathExtTests
{
	private static Fix64 F(double value) => (Fix64)value;

	// Tolerances roughly match the existing Pow() test (5-digit accuracy floor)
	// while staying tight enough to catch real regressions.
	private const double ExpDelta = 1e-4;
	private const double Pow10Delta = 1e-4;
	private const double CbrtDelta = 1e-5;
	private const double Sech2Delta = 1e-5;

	// --- Constants ---------------------------------------------------------

	[Fact]
	public void E_MatchesMathE()
	{
		Assert.True(Math.Abs((double)Fix64.E - Math.E) < 1e-9);
	}

	[Fact]
	public void Tau_EqualsPiTimes2()
	{
		Assert.Equal(Fix64.PiTimes2, Fix64.Tau);
	}

	[Fact]
	public void Tau_MatchesMathTau()
	{
		Assert.True(Math.Abs((double)Fix64.Tau - Math.Tau) < 1e-9);
	}

	// --- Exp ---------------------------------------------------------------

	[Fact]
	public void Exp_Zero_IsOne()
	{
		Assert.Equal(Fix64.One, Fix64.Exp(Fix64.Zero));
	}

	[Theory]
	[InlineData(1.0)]
	[InlineData(2.0)]
	[InlineData(-1.0)]
	[InlineData(-3.5)]
	[InlineData(5.0)]
	[InlineData(0.5)]
	public void Exp_MatchesMathExp(double x)
	{
		double expected = Math.Exp(x);
		double actual = (double)Fix64.Exp(F(x));
		double rel = Math.Abs((actual - expected) / Math.Max(1e-9, Math.Abs(expected)));
		Assert.True(rel < ExpDelta, $"Exp({x}): expected {expected}, got {actual}, rel err {rel}");
	}

	[Fact]
	public void Exp_OfOne_IsApproximatelyE()
	{
		double actual = (double)Fix64.Exp(Fix64.One);
		Assert.True(Math.Abs(actual - Math.E) < 1e-4);
	}

	[Fact]
	public void Exp2_DelegatesToPow2()
	{
		// Exp2(x) is the public surface for Pow2; verify a few known values.
		Assert.Equal(Fix64.One, Fix64.Exp2(Fix64.Zero));
		Assert.Equal((Fix64)2, Fix64.Exp2(Fix64.One));
		Assert.Equal((Fix64)4, Fix64.Exp2((Fix64)2));
		Assert.Equal((Fix64)0.5, Fix64.Exp2(-Fix64.One));
	}

	// --- Pow10 -------------------------------------------------------------

	[Fact]
	public void Pow10_Zero_IsOne()
	{
		Assert.Equal(Fix64.One, Fix64.Pow10(Fix64.Zero));
	}

	[Theory]
	[InlineData(1.0, 10.0)]
	[InlineData(2.0, 100.0)]
	[InlineData(3.0, 1000.0)]
	[InlineData(-1.0, 0.1)]
	[InlineData(-2.0, 0.01)]
	[InlineData(0.5, 3.16227766)]
	public void Pow10_MatchesMathPow10(double x, double expected)
	{
		double actual = (double)Fix64.Pow10(F(x));
		double rel = Math.Abs((actual - expected) / expected);
		Assert.True(rel < Pow10Delta, $"Pow10({x}): expected {expected}, got {actual}, rel err {rel}");
	}

	// --- Cbrt --------------------------------------------------------------

	[Fact]
	public void Cbrt_Zero_IsZero()
	{
		Assert.Equal(Fix64.Zero, Fix64.Cbrt(Fix64.Zero));
	}

	[Theory]
	[InlineData(1.0, 1.0)]
	[InlineData(8.0, 2.0)]
	[InlineData(27.0, 3.0)]
	[InlineData(64.0, 4.0)]
	[InlineData(125.0, 5.0)]
	[InlineData(0.125, 0.5)]
	public void Cbrt_PositivePerfectCubes(double x, double expected)
	{
		double actual = (double)Fix64.Cbrt(F(x));
		Assert.True(Math.Abs(actual - expected) < CbrtDelta, $"Cbrt({x}): expected {expected}, got {actual}");
	}

	[Theory]
	[InlineData(-1.0, -1.0)]
	[InlineData(-8.0, -2.0)]
	[InlineData(-27.0, -3.0)]
	public void Cbrt_NegativeIsAntisymmetric(double x, double expected)
	{
		double actual = (double)Fix64.Cbrt(F(x));
		Assert.True(Math.Abs(actual - expected) < CbrtDelta, $"Cbrt({x}): expected {expected}, got {actual}");
	}

	[Theory]
	[InlineData(2.0)]
	[InlineData(7.5)]
	[InlineData(100.0)]
	[InlineData(0.3)]
	public void Cbrt_MatchesMathCbrt(double x)
	{
		double expected = Math.Cbrt(x);
		double actual = (double)Fix64.Cbrt(F(x));
		double rel = Math.Abs((actual - expected) / expected);
		Assert.True(rel < CbrtDelta, $"Cbrt({x}): expected {expected}, got {actual}, rel err {rel}");
	}

	// --- Sech2 -------------------------------------------------------------

	[Fact]
	public void Sech2_Zero_IsOne()
	{
		double actual = (double)Fix64.Sech2(Fix64.Zero);
		Assert.True(Math.Abs(actual - 1.0) < Sech2Delta);
	}

	[Theory]
	[InlineData(1.0)]
	[InlineData(2.0)]
	[InlineData(0.5)]
	public void Sech2_IsSymmetric(double x)
	{
		// sech²(-x) = sech²(x)
		Fix64 a = Fix64.Sech2(F(x));
		Fix64 b = Fix64.Sech2(F(-x));
		double rel = Math.Abs((double)(a - b)) / Math.Max(1e-9, (double)a);
		Assert.True(rel < Sech2Delta, $"Sech2({x}) vs Sech2({-x}): {a} vs {b}");
	}

	[Theory]
	[InlineData(0.5)]
	[InlineData(1.0)]
	[InlineData(2.0)]
	[InlineData(-1.5)]
	public void Sech2_MatchesReference(double x)
	{
		// sech²(x) = 1 / cosh²(x)
		double cosh = Math.Cosh(x);
		double expected = 1.0 / (cosh * cosh);
		double actual = (double)Fix64.Sech2(F(x));
		double rel = Math.Abs((actual - expected) / expected);
		Assert.True(rel < Sech2Delta, $"Sech2({x}): expected {expected}, got {actual}, rel err {rel}");
	}

	// --- PowI --------------------------------------------------------------

	[Fact]
	public void PowI_AnyBase_ZeroExponent_IsOne()
	{
		Assert.Equal(Fix64.One, Fix64.PowI((Fix64)5, 0));
		Assert.Equal(Fix64.One, Fix64.PowI(Fix64.Zero, 0));
		Assert.Equal(Fix64.One, Fix64.PowI((Fix64)(-7), 0));
	}

	[Theory]
	[InlineData(2.0, 1, 2.0)]
	[InlineData(2.0, 2, 4.0)]
	[InlineData(2.0, 3, 8.0)]
	[InlineData(2.0, 10, 1024.0)]
	[InlineData(3.0, 4, 81.0)]
	[InlineData(5.0, 3, 125.0)]
	[InlineData(10.0, 5, 100000.0)]
	public void PowI_PositiveExponent_MatchesIntegerPow(double b, int n, double expected)
	{
		Assert.Equal(F(expected), Fix64.PowI(F(b), n));
	}

	[Theory]
	[InlineData(2.0, -1, 0.5)]
	[InlineData(2.0, -2, 0.25)]
	[InlineData(4.0, -2, 0.0625)]
	public void PowI_NegativeExponent_IsReciprocalOfPositive(double b, int n, double expected)
	{
		double actual = (double)Fix64.PowI(F(b), n);
		Assert.True(Math.Abs(actual - expected) < 1e-9, $"PowI({b}, {n}): expected {expected}, got {actual}");
	}

	[Theory]
	[InlineData(-2.0, 3, -8.0)]
	[InlineData(-2.0, 4, 16.0)]
	[InlineData(-3.0, 5, -243.0)]
	public void PowI_NegativeBase_TracksParity(double b, int n, double expected)
	{
		Assert.Equal(F(expected), Fix64.PowI(F(b), n));
	}

	[Fact]
	public void PowI_FractionalBase_Works()
	{
		// 0.5^4 = 0.0625
		Assert.Equal((Fix64)0.0625, Fix64.PowI((Fix64)0.5, 4));
	}
}
