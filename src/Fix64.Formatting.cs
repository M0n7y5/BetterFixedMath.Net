// submodules/BetterFixedMath.Net/src/Fix64.Formatting.cs
using System;
using System.Globalization;

namespace BetterFixedMath;

public readonly partial struct Fix64
    : ISpanFormattable, IUtf8SpanFormattable, IParsable<Fix64>, ISpanParsable<Fix64>
{
    public override string ToString() => ((decimal)this).ToString(CultureInfo.InvariantCulture);

    public string ToString(string? format, IFormatProvider? provider)
        => ((decimal)this).ToString(format, provider);

    public bool TryFormat(Span<char> destination, out int charsWritten, ReadOnlySpan<char> format, IFormatProvider? provider)
        => ((decimal)this).TryFormat(destination, out charsWritten, format, provider);

    public bool TryFormat(Span<byte> utf8Destination, out int bytesWritten, ReadOnlySpan<char> format, IFormatProvider? provider)
        => ((decimal)this).TryFormat(utf8Destination, out bytesWritten, format, provider);

    // Converts a decimal value to Fix64 using round-to-nearest (AwayFromZero) rather than the
    // truncation that the explicit cast operator applies.  This ensures that the decimal
    // representation produced by ToString() round-trips bit-identically back to the original
    // Fix64 value: decimal's string form is exact, but multiplying by 2^32 can introduce a tiny
    // sub-ULP residual (e.g. -7654800384476548610.9999…) that truncation rounds the wrong way.
    private static Fix64 FromDecimalRounded(decimal d)
        => FromRaw((long)decimal.Round(d * ONE_DECIMAL, 0, MidpointRounding.AwayFromZero));

    private const decimal ONE_DECIMAL = (decimal)(1L << 32);

    public static Fix64 Parse(string s, NumberStyles style, IFormatProvider? provider)
    {
        var d = decimal.Parse(s, style, provider);
        if (d > (decimal)MaxValue || d < (decimal)MinValue)
        {
            throw new OverflowException();
        }
        return FromDecimalRounded(d);
    }

    public static Fix64 Parse(ReadOnlySpan<char> s, NumberStyles style, IFormatProvider? provider)
    {
        var d = decimal.Parse(s, style, provider);
        if (d > (decimal)MaxValue || d < (decimal)MinValue)
        {
            throw new OverflowException();
        }
        return FromDecimalRounded(d);
    }

    public static bool TryParse(string? s, NumberStyles style, IFormatProvider? provider, out Fix64 result)
    {
        if (decimal.TryParse(s, style, provider, out var d) && d <= (decimal)MaxValue && d >= (decimal)MinValue)
        {
            result = FromDecimalRounded(d);
            return true;
        }
        result = default;
        return false;
    }

    public static bool TryParse(ReadOnlySpan<char> s, NumberStyles style, IFormatProvider? provider, out Fix64 result)
    {
        if (decimal.TryParse(s, style, provider, out var d) && d <= (decimal)MaxValue && d >= (decimal)MinValue)
        {
            result = FromDecimalRounded(d);
            return true;
        }
        result = default;
        return false;
    }
}
