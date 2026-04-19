using System.Runtime.CompilerServices;

namespace BetterFixedMath;

public readonly partial struct Fix64
{
	// Helpers added incrementally in Tasks 13-26.
	// All helpers are [MethodImpl(MethodImplOptions.AggressiveInlining)] unless annotated otherwise.

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static Fix64 Min(Fix64 a, Fix64 b) => a <= b ? a : b;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static Fix64 Max(Fix64 a, Fix64 b) => a >= b ? a : b;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static Fix64 Clamp(Fix64 value, Fix64 min, Fix64 max)
	{
		if (value < min) return min;
		if (value > max) return max;
		return value;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static Fix64 Saturate(Fix64 value) => Clamp(value, Zero, One);

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static Fix64 Lerp(Fix64 a, Fix64 b, Fix64 t) => a + (b - a) * t;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static Fix64 InverseLerp(Fix64 a, Fix64 b, Fix64 value) => (value - a) / (b - a);

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static Fix64 SmoothStep(Fix64 edge0, Fix64 edge1, Fix64 x)
	{
		Fix64 t = Saturate((x - edge0) / (edge1 - edge0));
		return t * t * ((Fix64)3 - (Fix64)2 * t);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static Fix64 Remap(Fix64 value, Fix64 inMin, Fix64 inMax, Fix64 outMin, Fix64 outMax)
		=> Lerp(outMin, outMax, InverseLerp(inMin, inMax, value));

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static Fix64 Frac(Fix64 value) => value - Floor(value);

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static Fix64 Truncate(Fix64 value) => value >= Zero ? Floor(value) : Ceiling(value);

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static Fix64 CopySign(Fix64 magnitude, Fix64 sign)
	{
		Fix64 abs = Abs(magnitude);
		return sign < Zero ? -abs : abs;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool ApproximatelyEqual(Fix64 a, Fix64 b, Fix64 epsilon) => Abs(a - b) <= epsilon;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static Fix64 MoveTowards(Fix64 current, Fix64 target, Fix64 maxDelta)
	{
		Fix64 delta = target - current;
		Fix64 absDelta = Abs(delta);
		Fix64 absMax = Abs(maxDelta);
		if (absDelta <= absMax) return target;
		return current + CopySign(absMax, delta);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static (Fix64 Sin, Fix64 Cos) SinCos(Fix64 x) => (Sin(x), Cos(x));

	public static readonly Fix64 DegToRad = Pi / (Fix64)180;
	public static readonly Fix64 RadToDeg = (Fix64)180 / Pi;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static Fix64 NormalizeAngle(Fix64 radians)
	{
		Fix64 twoPi = PiTimes2;
		Fix64 wrapped = radians % twoPi;
		if (wrapped > Pi) wrapped -= twoPi;
		else if (wrapped < -Pi) wrapped += twoPi;
		return wrapped;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static Fix64 DeltaAngle(Fix64 fromRadians, Fix64 toRadians)
		=> NormalizeAngle(toRadians - fromRadians);

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static Fix64 MoveTowardsAngle(Fix64 currentRadians, Fix64 targetRadians, Fix64 maxDeltaRadians)
	{
		Fix64 delta = DeltaAngle(currentRadians, targetRadians);
		Fix64 absDelta = Abs(delta);
		Fix64 absMax = Abs(maxDeltaRadians);
		if (absDelta <= absMax) return NormalizeAngle(targetRadians);
		return NormalizeAngle(currentRadians + CopySign(absMax, delta));
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static Fix64 LerpAngle(Fix64 aRadians, Fix64 bRadians, Fix64 t)
	{
		Fix64 delta = DeltaAngle(aRadians, bRadians);
		return NormalizeAngle(aRadians + delta * t);
	}
}
