using Xunit;
using BetterFixedMath;

namespace BetterFixedMath.Tests;

public class Fix64MathTests
{
	private static Fix64 F(double value) => (Fix64)value;
	private static Fix64 Fraw(long raw) => Fix64.FromRaw(raw);
}
