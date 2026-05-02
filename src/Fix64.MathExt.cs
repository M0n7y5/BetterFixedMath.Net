using System.Runtime.CompilerServices;

namespace BetterFixedMath;

public readonly partial struct Fix64
{
	// Additional primitives used by Project Parabola procgen and other downstream
	// callers that need direct exp / cbrt / sech² / integer-power / Pow10 entry points
	// without re-deriving them through the general Pow(b, exp) path.

	/// <summary>The base of the natural logarithm, e ≈ 2.71828182845904523536.</summary>
	public static readonly Fix64 E = (Fix64)2.7182818284590452353602874714M;

	/// <summary>τ = 2π ≈ 6.28318530717958647693. Alias of <see cref="PiTimes2"/>.</summary>
	public static readonly Fix64 Tau = PiTimes2;

	// log2(e) = 1 / ln(2) ≈ 1.44269504088896340736
	private static readonly Fix64 Log2OfE = (Fix64)1.4426950408889634073599246810M;

	// log2(10) ≈ 3.32192809488736234787
	private static readonly Fix64 Log2Of10 = (Fix64)3.3219280948873623478703194295M;

	private static readonly Fix64 OneThird = (Fix64)0.3333333333333333333333333333M;

	private static readonly Fix64 Two = (Fix64)2;
	private static readonly Fix64 Three = (Fix64)3;
	private static readonly Fix64 Four = (Fix64)4;

	/// <summary>
	/// Returns 2 raised to the specified power. Public surface over the internal
	/// <c>Pow2</c> helper; handy when callers want to skip the <c>Pow(b, exp)</c>
	/// general path and go straight to the base-2 primitive that everything else
	/// is built on.
	/// </summary>
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static Fix64 Exp2(Fix64 x) => Pow2(x);

	/// <summary>
	/// Returns e raised to the specified power. Computed via the internal
	/// <c>Pow2(x · log2(e))</c> primitive, avoiding the cost of the general
	/// <c>Pow(b, exp)</c> path which would re-derive log<sub>2</sub>(e) every call.
	/// </summary>
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static Fix64 Exp(Fix64 x) => Pow2(x * Log2OfE);

	/// <summary>
	/// Returns 10 raised to the specified power. Useful for the
	/// <c>10^[Fe/H]</c>-style metallicity-fraction conversions.
	/// </summary>
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static Fix64 Pow10(Fix64 x) => Pow2(x * Log2Of10);

	/// <summary>
	/// Returns the cube root of a specified number. Domain is all of
	/// <see cref="Fix64"/>: <c>Cbrt(-x) = -Cbrt(x)</c>. Internally seeds with
	/// <c>Pow(|x|, 1/3)</c> and applies a single Newton-Raphson refinement
	/// (<c>y ← (2y + x/y²) / 3</c>) for sub-ULP accuracy on typical inputs.
	/// </summary>
	public static Fix64 Cbrt(Fix64 x)
	{
		if (x._rawValue == 0L) return Zero;
		bool negative = x._rawValue < 0L;
		Fix64 magnitude = negative ? -x : x;

		// Seed with Pow(|x|, 1/3). Pow handles range reduction internally.
		Fix64 y = Pow(magnitude, OneThird);

		// One Newton-Raphson step on f(y) = y³ - |x|: y ← (2y + |x|/y²) / 3.
		Fix64 y2 = y * y;
		if (y2._rawValue != 0L)
		{
			y = (Two * y + magnitude / y2) / Three;
		}

		return negative ? -y : y;
	}

	/// <summary>
	/// Returns the squared hyperbolic secant of <paramref name="x"/>:
	/// <c>sech²(x) = 4 / (e^x + e^-x)²</c>. Used by the disk-density vertical
	/// profile <c>sech²(z / 2h_z)</c>; saturates to zero when |x| is large enough
	/// that <c>Exp(|x|)</c> overflows.
	/// </summary>
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static Fix64 Sech2(Fix64 x)
	{
		Fix64 sum = Exp(x) + Exp(-x);
		if (sum._rawValue == 0L) return Zero;
		Fix64 sech = Two / sum;
		return sech * sech;
	}

	/// <summary>
	/// Returns <paramref name="x"/> raised to a non-negative <see cref="int"/>
	/// power via exponentiation-by-squaring. Faster and exact-up-to-overflow vs
	/// the general <see cref="Pow(Fix64, Fix64)"/> path. Negative exponents are
	/// computed as <c>1 / PowI(x, -n)</c>; <c>n = 0</c> returns <see cref="One"/>
	/// (including the <c>0^0 = 1</c> convention).
	/// </summary>
	public static Fix64 PowI(Fix64 x, int n)
	{
		if (n == 0) return One;
		if (n < 0) return One / PowI(x, -n);

		Fix64 result = One;
		Fix64 baseX = x;
		while (n > 0)
		{
			if ((n & 1) != 0) result = result * baseX;
			n >>= 1;
			if (n > 0) baseX = baseX * baseX;
		}
		return result;
	}
}
