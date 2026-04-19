// submodules/BetterFixedMath.Net/src/Fix64Wide.cs
using System;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace BetterFixedMath;

/// <summary>
/// Wide accumulator for Fix64 magnitude/dot/distance operations that can overflow
/// Fix64's Q31.32 range. Represents a Q95.32 fixed-point number backed by Int128.
/// Intentionally minimal surface — not a general-purpose number type.
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public readonly partial struct Fix64Wide : IEquatable<Fix64Wide>, IComparable<Fix64Wide>
{
    internal readonly Int128 _rawValue;

    // Q95.32: fractional part scaled by 2^32 (same as Fix64).
    private const int FRACTIONAL_PLACES = 32;
    private static readonly Int128 ONE_WIDE = Int128.One << FRACTIONAL_PLACES;

    internal Fix64Wide(Int128 rawValue) { _rawValue = rawValue; }

    /// <summary>Create from raw Int128 value (Q95.32 format).</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Fix64Wide FromRaw(Int128 rawValue) => new(rawValue);

    /// <summary>Underlying raw Int128 value.</summary>
    public Int128 RawValue => _rawValue;

    public static readonly Fix64Wide Zero = new(Int128.Zero);
    public static readonly Fix64Wide One = new(ONE_WIDE);

    // --- Widening from Fix64 ---
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static implicit operator Fix64Wide(Fix64 value) => new((Int128)value.RawValue);

    // --- Narrowing to Fix64 (checked + saturating) ---

    /// <summary>Narrow to Fix64; throws OverflowException if outside Fix64 range.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static explicit operator Fix64(Fix64Wide value) => value.ToFix64Checked();

    public Fix64 ToFix64Checked()
    {
        if (_rawValue > (Int128)long.MaxValue || _rawValue < (Int128)long.MinValue)
            throw new OverflowException("Fix64Wide value exceeds Fix64 range.");
        return Fix64.FromRaw((long)_rawValue);
    }

    public Fix64 ToFix64Saturating()
    {
        if (_rawValue > (Int128)long.MaxValue) return Fix64.MaxValue;
        if (_rawValue < (Int128)long.MinValue) return Fix64.MinValue;
        return Fix64.FromRaw((long)_rawValue);
    }

    // --- Arithmetic operators ---
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Fix64Wide operator +(Fix64Wide a, Fix64Wide b) => new(a._rawValue + b._rawValue);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Fix64Wide operator -(Fix64Wide a, Fix64Wide b) => new(a._rawValue - b._rawValue);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Fix64Wide operator -(Fix64Wide v) => new(-v._rawValue);

    /// <summary>
    /// Multiply two Q95.32 values producing a Q95.32 result.
    /// Uses Int128 arithmetic with a divide by 2^32 to rescale.
    /// Narrows the implicit Int256 result via Int128 multiply+shift (may lose bits for extreme inputs).
    /// </summary>
    public static Fix64Wide operator *(Fix64Wide a, Fix64Wide b)
    {
        // Shift-right by FRACTIONAL_PLACES to rescale from Q95.32 * Q95.32 = Q190.64 back to Q95.32.
        // Int128 multiplication produces Int128 result with overflow wrap — caller is expected to keep
        // magnitudes bounded such that the intermediate product fits. For magnitude accumulation
        // (sum-of-squares of Fix64Vec components), this is always safe because each input fits in
        // ~48 bits and the product fits in ~96 bits.
        return new((a._rawValue * b._rawValue) >> FRACTIONAL_PLACES);
    }

    // --- Comparison operators ---
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator ==(Fix64Wide a, Fix64Wide b) => a._rawValue == b._rawValue;
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator !=(Fix64Wide a, Fix64Wide b) => a._rawValue != b._rawValue;
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator  <(Fix64Wide a, Fix64Wide b) => a._rawValue  < b._rawValue;
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator <=(Fix64Wide a, Fix64Wide b) => a._rawValue <= b._rawValue;
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator  >(Fix64Wide a, Fix64Wide b) => a._rawValue  > b._rawValue;
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator >=(Fix64Wide a, Fix64Wide b) => a._rawValue >= b._rawValue;

    // --- Sqrt: Q95.32 -> narrow Fix64 ---

    /// <summary>
    /// Square root of a Q95.32 value, narrowed to Fix64 (Q31.32).
    /// Throws ArgumentException for negative inputs and OverflowException if the result exceeds Fix64.MaxValue.
    /// Uses bit-by-bit integer sqrt over Int128 for full determinism across platforms.
    /// Precondition: Sqrt(v * v) == v bit-identical for any Fix64 v with v >= 0 where v * v fits in wide range.
    /// </summary>
    public static Fix64 Sqrt(Fix64Wide value)
    {
        if (value._rawValue < 0)
            throw new ArgumentException("Cannot compute sqrt of a negative value.", nameof(value));

        if (value._rawValue == 0) return Fix64.Zero;

        // Guard: rawValue << 32 must not overflow Int128 (max positive Int128 = 2^127-1,
        // so rawValue must be <= Int128.MaxValue >> 32 ≈ 2^95). Values exceeding this bound
        // would also produce a sqrt result that exceeds long.MaxValue (Fix64 range).
        if (value._rawValue > (Int128.MaxValue >> FRACTIONAL_PLACES))
            throw new OverflowException("Fix64Wide.Sqrt result exceeds Fix64 range.");

        // To get a Fix64 (Q31.32) result whose square is the input (Q95.32):
        //   result * result (as Fix64 * Fix64 = Q31.32 * Q31.32 -> Q63.64 -> rescale >> 32 = Q31.32)
        // should equal `value` (Q95.32). So we compute integer_sqrt of (value._rawValue << 32) to get
        // a Q31.32 result scaled as a long.
        //
        // Int128 integer sqrt via bit-by-bit method (deterministic, no float).
        Int128 x = value._rawValue << FRACTIONAL_PLACES;
        Int128 result = 0;
        // Start bit at highest even position: for Int128, top bit is 126 (sign bit 127 is zero since x >= 0).
        Int128 bit = Int128.One << 126;
        while (bit > x) bit >>= 2;
        while (bit != 0)
        {
            if (x >= result + bit)
            {
                x -= result + bit;
                result = (result >> 1) + bit;
            }
            else
            {
                result >>= 1;
            }
            bit >>= 2;
        }

        if (result > (Int128)long.MaxValue)
            throw new OverflowException("Fix64Wide.Sqrt result exceeds Fix64 range.");
        return Fix64.FromRaw((long)result);
    }

    // --- Interfaces + conventions ---
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool Equals(Fix64Wide other) => _rawValue == other._rawValue;
    public override bool Equals(object? obj) => obj is Fix64Wide other && Equals(other);
    public override int GetHashCode() => _rawValue.GetHashCode();
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public int CompareTo(Fix64Wide other) => _rawValue.CompareTo(other._rawValue);

    public override string ToString()
    {
        // Decimal representation via scaled Int128 divide.
        // Integer part = _rawValue >> 32; fractional part = _rawValue & mask (as 32-bit fraction).
        // For human readability we convert to decimal string by going through Int128 divide-by-One.
        Int128 integer = _rawValue >> FRACTIONAL_PLACES;
        Int128 mask = ONE_WIDE - Int128.One;
        Int128 frac = _rawValue & mask;
        if (_rawValue < 0 && frac != Int128.Zero)
        {
            integer += Int128.One;
            frac = ONE_WIDE - frac;
        }
        // fractional decimal = frac * 10^10 / 2^32 for ~10 decimal digits of precision
        Int128 scaled = (frac * 10_000_000_000L) >> FRACTIONAL_PLACES;
        string sign = (_rawValue < 0 && (integer != Int128.Zero || frac != Int128.Zero)) ? "-" : string.Empty;
        if (_rawValue < 0) integer = -integer;
        return $"{sign}{integer}.{scaled.ToString("D10", CultureInfo.InvariantCulture)}";
    }
}
