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
}
