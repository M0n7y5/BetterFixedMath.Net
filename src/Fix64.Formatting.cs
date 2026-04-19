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

    public static Fix64 Parse(string s, NumberStyles style, IFormatProvider? provider)
    {
        var d = decimal.Parse(s, style, provider);
        if (d > (decimal)MaxValue || d < (decimal)MinValue)
        {
            throw new OverflowException();
        }
        return (Fix64)d;
    }

    public static Fix64 Parse(ReadOnlySpan<char> s, NumberStyles style, IFormatProvider? provider)
    {
        var d = decimal.Parse(s, style, provider);
        if (d > (decimal)MaxValue || d < (decimal)MinValue)
        {
            throw new OverflowException();
        }
        return (Fix64)d;
    }

    public static bool TryParse(string? s, NumberStyles style, IFormatProvider? provider, out Fix64 result)
    {
        if (decimal.TryParse(s, style, provider, out var d) && d <= (decimal)MaxValue && d >= (decimal)MinValue)
        {
            result = (Fix64)d;
            return true;
        }
        result = default;
        return false;
    }

    public static bool TryParse(ReadOnlySpan<char> s, NumberStyles style, IFormatProvider? provider, out Fix64 result)
    {
        if (decimal.TryParse(s, style, provider, out var d) && d <= (decimal)MaxValue && d >= (decimal)MinValue)
        {
            result = (Fix64)d;
            return true;
        }
        result = default;
        return false;
    }
}
