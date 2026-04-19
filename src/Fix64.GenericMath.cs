// submodules/BetterFixedMath.Net/src/Fix64.GenericMath.cs
using System;
using System.Globalization;
using System.Numerics;

namespace BetterFixedMath;

public readonly partial struct Fix64
	: INumber<Fix64>,
	  ISignedNumber<Fix64>,
	  IMinMaxValue<Fix64>
{
	// INumberBase<Fix64> identity members
	static Fix64 INumberBase<Fix64>.One => One;
	static Fix64 INumberBase<Fix64>.Zero => Zero;
	static int INumberBase<Fix64>.Radix => 2;
	static Fix64 IAdditiveIdentity<Fix64, Fix64>.AdditiveIdentity => Zero;
	static Fix64 IMultiplicativeIdentity<Fix64, Fix64>.MultiplicativeIdentity => One;

	// ISignedNumber<Fix64>
	static Fix64 ISignedNumber<Fix64>.NegativeOne => new Fix64(-ONE);

	// IMinMaxValue<Fix64>
	static Fix64 IMinMaxValue<Fix64>.MaxValue => MaxValue;
	static Fix64 IMinMaxValue<Fix64>.MinValue => MinValue;

	// INumberBase<Fix64> predicates
	static bool INumberBase<Fix64>.IsCanonical(Fix64 value) => true;
	static bool INumberBase<Fix64>.IsZero(Fix64 value) => value._rawValue == 0L;
	static bool INumberBase<Fix64>.IsNegative(Fix64 value) => value._rawValue < 0L;
	static bool INumberBase<Fix64>.IsPositive(Fix64 value) => value._rawValue > 0L;
	static bool INumberBase<Fix64>.IsFinite(Fix64 value) => true;
	static bool INumberBase<Fix64>.IsInfinity(Fix64 value) => false;
	static bool INumberBase<Fix64>.IsPositiveInfinity(Fix64 value) => false;
	static bool INumberBase<Fix64>.IsNegativeInfinity(Fix64 value) => false;
	static bool INumberBase<Fix64>.IsNaN(Fix64 value) => false;
	static bool INumberBase<Fix64>.IsInteger(Fix64 value) => (value._rawValue & FRACTIONAL_MASK) == 0L;
	static bool INumberBase<Fix64>.IsEvenInteger(Fix64 value)
		=> (value._rawValue & FRACTIONAL_MASK) == 0L && ((value._rawValue >> FRACTIONAL_PLACES) & 1L) == 0L;
	static bool INumberBase<Fix64>.IsOddInteger(Fix64 value)
		=> (value._rawValue & FRACTIONAL_MASK) == 0L && ((value._rawValue >> FRACTIONAL_PLACES) & 1L) != 0L;
	static bool INumberBase<Fix64>.IsNormal(Fix64 value) => value._rawValue != 0L;
	static bool INumberBase<Fix64>.IsSubnormal(Fix64 value) => false;
	static bool INumberBase<Fix64>.IsRealNumber(Fix64 value) => true;
	static bool INumberBase<Fix64>.IsComplexNumber(Fix64 value) => false;
	static bool INumberBase<Fix64>.IsImaginaryNumber(Fix64 value) => false;

	static Fix64 INumberBase<Fix64>.Abs(Fix64 value) => Abs(value);

	static Fix64 INumberBase<Fix64>.MaxMagnitude(Fix64 x, Fix64 y) => Abs(x) >= Abs(y) ? x : y;
	static Fix64 INumberBase<Fix64>.MaxMagnitudeNumber(Fix64 x, Fix64 y) => Abs(x) >= Abs(y) ? x : y;
	static Fix64 INumberBase<Fix64>.MinMagnitude(Fix64 x, Fix64 y) => Abs(x) <= Abs(y) ? x : y;
	static Fix64 INumberBase<Fix64>.MinMagnitudeNumber(Fix64 x, Fix64 y) => Abs(x) <= Abs(y) ? x : y;

	// INumber<Fix64> methods — delegate to existing helpers
	static Fix64 INumber<Fix64>.Clamp(Fix64 value, Fix64 min, Fix64 max) => Clamp(value, min, max);
	static Fix64 INumber<Fix64>.CopySign(Fix64 value, Fix64 sign) => CopySign(value, sign);
	static Fix64 INumber<Fix64>.Max(Fix64 x, Fix64 y) => Max(x, y);
	static Fix64 INumber<Fix64>.MaxNumber(Fix64 x, Fix64 y) => Max(x, y);
	static Fix64 INumber<Fix64>.Min(Fix64 x, Fix64 y) => Min(x, y);
	static Fix64 INumber<Fix64>.MinNumber(Fix64 x, Fix64 y) => Min(x, y);
	static int INumber<Fix64>.Sign(Fix64 value) => Sign(value);

	// Parse/TryParse explicit-interface dispatch. Real implementations land in Task 16 (Fix64.Formatting.cs).
	// Until then, these delegate to stub Parse/TryParse defined below.
	static Fix64 INumberBase<Fix64>.Parse(string s, NumberStyles style, IFormatProvider? provider)
		=> Parse(s, style, provider);
	static Fix64 INumberBase<Fix64>.Parse(ReadOnlySpan<char> s, NumberStyles style, IFormatProvider? provider)
		=> Parse(s, style, provider);
	static bool INumberBase<Fix64>.TryParse(string? s, NumberStyles style, IFormatProvider? provider, out Fix64 result)
		=> TryParse(s, style, provider, out result);
	static bool INumberBase<Fix64>.TryParse(ReadOnlySpan<char> s, NumberStyles style, IFormatProvider? provider, out Fix64 result)
		=> TryParse(s, style, provider, out result);
	static Fix64 IParsable<Fix64>.Parse(string s, IFormatProvider? provider) => Parse(s, NumberStyles.Number, provider);
	static bool IParsable<Fix64>.TryParse(string? s, IFormatProvider? provider, out Fix64 result)
		=> TryParse(s, NumberStyles.Number, provider, out result);
	static Fix64 ISpanParsable<Fix64>.Parse(ReadOnlySpan<char> s, IFormatProvider? provider)
		=> Parse(s, NumberStyles.Number, provider);
	static bool ISpanParsable<Fix64>.TryParse(ReadOnlySpan<char> s, IFormatProvider? provider, out Fix64 result)
		=> TryParse(s, NumberStyles.Number, provider, out result);

	// TryConvertFrom*/TryConvertTo* explicit-interface dispatch — real impl lands in Task 14.
	static bool INumberBase<Fix64>.TryConvertFromChecked<TOther>(TOther value, out Fix64 result)
		=> TryConvertFromImpl(value, out result, isChecked: true);
	static bool INumberBase<Fix64>.TryConvertFromSaturating<TOther>(TOther value, out Fix64 result)
		=> TryConvertFromImpl(value, out result, isChecked: false);
	static bool INumberBase<Fix64>.TryConvertFromTruncating<TOther>(TOther value, out Fix64 result)
		=> TryConvertFromImpl(value, out result, isChecked: false);
	static bool INumberBase<Fix64>.TryConvertToChecked<TOther>(Fix64 value, out TOther result)
		=> TryConvertToImpl(value, out result, isChecked: true);
	static bool INumberBase<Fix64>.TryConvertToSaturating<TOther>(Fix64 value, out TOther result)
		=> TryConvertToImpl(value, out result, isChecked: false);
	static bool INumberBase<Fix64>.TryConvertToTruncating<TOther>(Fix64 value, out TOther result)
		=> TryConvertToImpl(value, out result, isChecked: false);

	private static bool TryConvertFromImpl<TOther>(TOther value, out Fix64 result, bool isChecked)
		where TOther : INumberBase<TOther>
	{
		// Route via double intermediate. Lossy beyond ~15 decimal digits.
		// double.CreateChecked<TOther> is the public API path; TryConvertToChecked is protected
		// and not callable from a generic constraint context outside the implementing type.
		double d;
		try
		{
			d = double.CreateChecked(value);
		}
		catch (OverflowException)
		{
			if (isChecked)
				throw;
			// Saturating: can't determine sign easily after overflow, fall back to returning false.
			result = default;
			return false;
		}
		catch (NotSupportedException)
		{
			result = default;
			return false;
		}

		// Check the value fits in Fix64's representable range before casting.
		if (d > (double)MaxValue || d < (double)MinValue)
		{
			if (isChecked)
			{
				throw new OverflowException();
			}
			// Saturating / Truncating: clamp.
			result = d > 0 ? MaxValue : MinValue;
			return true;
		}
		result = (Fix64)d;
		return true;
	}

	private static bool TryConvertToImpl<TOther>(Fix64 value, out TOther result, bool isChecked)
		where TOther : INumberBase<TOther>
	{
		// Route via double intermediate.
		// TOther.CreateChecked/CreateSaturating<double> is the public API; TryConvertFromChecked
		// is protected and not reliably callable from a generic constraint context.
		double d = (double)value;
		try
		{
			result = isChecked
				? TOther.CreateChecked(d)
				: TOther.CreateSaturating(d);
			return true;
		}
		catch (OverflowException) when (isChecked)
		{
			throw;
		}
		catch (NotSupportedException)
		{
			result = default!;
			return false;
		}
	}

	// Test-only accessors. Internal so xUnit (with InternalsVisibleTo) can call them.
	internal static bool TryConvertFromIntForTest(int value, out Fix64 result)
		=> TryConvertFromImpl(value, out result, isChecked: false);
	internal static bool TryConvertFromDoubleForTest(double value, out Fix64 result)
		=> TryConvertFromImpl(value, out result, isChecked: false);
	internal static bool TryConvertFromDoubleCheckedForTest(double value, out Fix64 result)
		=> TryConvertFromImpl(value, out result, isChecked: true);
	internal static bool TryConvertToIntForTest(Fix64 value, out int result)
		=> TryConvertToImpl(value, out result, isChecked: false);
	internal static bool TryConvertToDoubleForTest(Fix64 value, out double result)
		=> TryConvertToImpl(value, out result, isChecked: false);

	// Parse/TryParse stubs — replaced by real implementations in Fix64.Formatting.cs during Task 16.
	// Parse throws so stray use surfaces loudly; TryParse returns false so conformance dispatch
	// is well-defined in the Task 12–15 gap window (callers get `default, false` which matches
	// the real "malformed input" contract).
	private const string ParseStubMessage = "Fix64.Parse is implemented in Task 16 (Fix64.Formatting.cs)";
	public static Fix64 Parse(string s, NumberStyles style, IFormatProvider? provider)
		=> throw new NotImplementedException(ParseStubMessage);
	public static Fix64 Parse(ReadOnlySpan<char> s, NumberStyles style, IFormatProvider? provider)
		=> throw new NotImplementedException(ParseStubMessage);
	public static bool TryParse(string? s, NumberStyles style, IFormatProvider? provider, out Fix64 result)
		{ result = default; return false; }
	public static bool TryParse(ReadOnlySpan<char> s, NumberStyles style, IFormatProvider? provider, out Fix64 result)
		{ result = default; return false; }

	// --- Stubs required by INumberBase<T>'s transitive interfaces.
	// Replaced by real implementations in Fix64.Formatting.cs during Task 16.
	// When Task 16 lands, these MUST be deleted from this file to avoid duplicate
	// explicit-interface implementations (same pattern as the Parse stubs above).
	string IFormattable.ToString(string? format, IFormatProvider? formatProvider) => ToString();
	bool ISpanFormattable.TryFormat(Span<char> destination, out int charsWritten, ReadOnlySpan<char> format, IFormatProvider? provider)
	{
		string s = ToString();
		if (s.TryCopyTo(destination))
		{
			charsWritten = s.Length;
			return true;
		}
		charsWritten = 0;
		return false;
	}

	// IComparable (non-generic) — required transitively by INumber<T>.
	int IComparable.CompareTo(object? obj)
	{
		if (obj is Fix64 other) return CompareTo(other);
		if (obj is null) return 1;
		throw new ArgumentException($"Object must be of type {nameof(Fix64)}", nameof(obj));
	}

}
