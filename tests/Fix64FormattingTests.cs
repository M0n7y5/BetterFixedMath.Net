// submodules/BetterFixedMath.Net/tests/Fix64FormattingTests.cs
using System;
using System.Globalization;
using System.Text;
using Xunit;

namespace BetterFixedMath.Tests;

public class Fix64FormattingTests
{
    [Theory]
    [InlineData("0", 0L)]
    [InlineData("1", 0x100000000L)]              // Fix64.One.RawValue == 1 << 32
    [InlineData("-1", -0x100000000L)]
    [InlineData("0.5", 0x80000000L)]
    [InlineData("-0.5", -0x80000000L)]
    public void Parse_KnownDecimalLiterals(string input, long expectedRaw)
    {
        var f = Fix64.Parse(input, NumberStyles.Number, CultureInfo.InvariantCulture);
        Assert.Equal(expectedRaw, f.RawValue);
    }

    [Theory]
    [InlineData("0", "0")]
    [InlineData("1", "1")]
    [InlineData("-1", "-1")]
    public void ToString_KnownValues(string expected, string input)
    {
        var f = Fix64.Parse(input, NumberStyles.Number, CultureInfo.InvariantCulture);
        Assert.Equal(expected, f.ToString());
    }

    [Fact]
    public void Roundtrip_RandomSample_BitIdentical()
    {
        var rng = new Random(0xCAFE);
        var bytes = new byte[8];
        for (int i = 0; i < 10_000; i++)
        {
            rng.NextBytes(bytes);
            long raw = BitConverter.ToInt64(bytes, 0);
            var original = Fix64.FromRaw(raw);

            // ToString → Parse must round-trip bit-identically.
            var s = original.ToString();
            var roundtripped = Fix64.Parse(s, NumberStyles.Number, CultureInfo.InvariantCulture);
            Assert.Equal(original.RawValue, roundtripped.RawValue);
        }
    }

    [Theory]
    [InlineData("en-US")]
    [InlineData("de-DE")]
    [InlineData("ja-JP")]
    public void Format_CultureInvariantWithExplicitInvariantCulture(string cultureName)
    {
        var culture = CultureInfo.GetCultureInfo(cultureName);
        var f = (Fix64)0.5m;

        // Output under each culture differs (German uses ',' as separator) — that's correct.
        var localFormatted = f.ToString("G", culture);
        var invariantFormatted = f.ToString("G", CultureInfo.InvariantCulture);

        Assert.Equal("0.5", invariantFormatted);

        // Parsing back under the same culture must round-trip.
        var roundtripped = Fix64.Parse(localFormatted, NumberStyles.Number, culture);
        Assert.Equal(f.RawValue, roundtripped.RawValue);
    }

    [Fact]
    public void TryFormat_Span_MatchesToString()
    {
        var f = (Fix64)3.14m;
        Span<char> buffer = stackalloc char[32];
        Assert.True(f.TryFormat(buffer, out int written, "G", CultureInfo.InvariantCulture));
        Assert.Equal(f.ToString("G", CultureInfo.InvariantCulture), new string(buffer[..written]));
    }

    [Fact]
    public void TryFormat_Utf8_MatchesUtf16Encoded()
    {
        var f = (Fix64)3.14m;
        Span<byte> utf8 = stackalloc byte[32];
        Assert.True(f.TryFormat(utf8, out int written, "G", CultureInfo.InvariantCulture));

        var utf16 = f.ToString("G", CultureInfo.InvariantCulture);
        Assert.Equal(Encoding.UTF8.GetBytes(utf16), utf8[..written].ToArray());
    }

    [Fact]
    public void TryParse_InvalidInput_ReturnsFalse()
    {
        Assert.False(Fix64.TryParse("not a number", NumberStyles.Number, CultureInfo.InvariantCulture, out _));
        Assert.False(Fix64.TryParse((string?)null, NumberStyles.Number, CultureInfo.InvariantCulture, out _));
    }
}
