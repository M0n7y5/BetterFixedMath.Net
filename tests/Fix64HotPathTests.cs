// submodules/BetterFixedMath.Net/tests/Fix64HotPathTests.cs
using System;
using System.Collections.Generic;
using Xunit;

namespace BetterFixedMath.Tests;

// Golden sentinels pinning Phase 1 behavior so later PRs can prove bit-identity.
// Coverage: *, /, Sqrt, Sin, Cos, CountLeadingZeroes. Modulus is deferred to Task 6
// (un-skip + raw-long oracle). Log2/Pow2 rely on CountLeadingZeroes internally, so
// Task 3's BitOperations swap will be gated by a targeted regression test there.
public class Fix64HotPathTests
{
    // Deterministic seeded RNG so the input set is stable across runs.
    private static IEnumerable<(long, long)> RandomPairs(int count, int seed = 0xBEEF)
    {
        var rng = new Random(seed);
        var bytes = new byte[16];
        for (int i = 0; i < count; i++)
        {
            rng.NextBytes(bytes);
            long a = BitConverter.ToInt64(bytes, 0);
            long b = BitConverter.ToInt64(bytes, 8);
            yield return (a, b);
        }
    }

    private static IEnumerable<long> EdgeCases() => new long[]
    {
        0L,
        1L,
        -1L,
        long.MinValue,
        long.MaxValue,
        Fix64.One.RawValue,
        -Fix64.One.RawValue,
        Fix64.PiOver2.RawValue,
        Fix64.Pi.RawValue,
    };

    [Fact]
    public void OperatorMul_HardCodedSentinels_ProducesExpectedRawValues()
    {
        // Sentinel values locked from Phase 1 output. Any bit-identity break here is a regression.
        Assert.Equal(0L, (Fix64.Zero * Fix64.One).RawValue);
        Assert.Equal(Fix64.One.RawValue, (Fix64.One * Fix64.One).RawValue);
        Assert.Equal(-Fix64.One.RawValue, (Fix64.One * -Fix64.One).RawValue);
        Assert.Equal(Fix64.MaxValue.RawValue, (Fix64.MaxValue * Fix64.One).RawValue);
        Assert.Equal(Fix64.MinValue.RawValue, (Fix64.MinValue * Fix64.One).RawValue);
        // Saturation: MaxValue * 2 saturates to MaxValue
        Assert.Equal(Fix64.MaxValue.RawValue, (Fix64.MaxValue * (Fix64)2).RawValue);
        // Saturation: MinValue * -1 saturates to MaxValue (by Phase 1's sign-XOR rule)
        Assert.Equal(Fix64.MaxValue.RawValue, (Fix64.MinValue * -Fix64.One).RawValue);
        // Saturation: MinValue * MinValue — both operands negative, true product overflows positive
        Assert.Equal(Fix64.MaxValue.RawValue, (Fix64.MinValue * Fix64.MinValue).RawValue);
    }

    [Fact]
    public void OperatorMul_RandomPairs_DoNotCrash()
    {
        // The sentinel test above pins exact behavior. This test confirms operator * is total
        // (never throws) over a large random sample. Phase 2 rewrite must remain total.
        foreach (var (a, b) in RandomPairs(100_000))
        {
            var x = Fix64.FromRaw(a);
            var y = Fix64.FromRaw(b);
            _ = x * y;
        }
    }

    [Fact]
    public void CountLeadingZeroes_KnownValues()
    {
        // Phase 2 uses BitOperations.LeadingZeroCount: LeadingZeroCount(0) == 64.
        Assert.Equal(64, Fix64.CountLeadingZeroesForTest(0UL));
        Assert.Equal(63, Fix64.CountLeadingZeroesForTest(1UL));
        Assert.Equal(0,  Fix64.CountLeadingZeroesForTest(0x8000_0000_0000_0000UL));
        Assert.Equal(32, Fix64.CountLeadingZeroesForTest(0x0000_0000_8000_0000UL));
    }

    [Fact]
    public void OperatorDiv_HardCodedSentinels()
    {
        Assert.Equal(Fix64.One.RawValue, (Fix64.One / Fix64.One).RawValue);
        Assert.Equal(-Fix64.One.RawValue, (Fix64.One / -Fix64.One).RawValue);
        Assert.Equal(0L, (Fix64.Zero / Fix64.One).RawValue);
        // Divide by very small produces large value
        var half = Fix64.One / (Fix64)2;
        Assert.Equal((Fix64)2, Fix64.One / half);
    }

    [Fact]
    public void Sqrt_HardCodedSentinels()
    {
        Assert.Equal(0L,             Fix64.Sqrt(Fix64.Zero).RawValue);
        Assert.Equal(Fix64.One.RawValue, Fix64.Sqrt(Fix64.One).RawValue);
        Assert.Equal((Fix64)2,        Fix64.Sqrt((Fix64)4));
        Assert.Equal((Fix64)3,        Fix64.Sqrt((Fix64)9));
    }

    // Sin/Cos intentionally use a tolerance window (not bit-exact) because the sin LUT
    // is scheduled for regeneration in PR 2 (Task 8). Post-regeneration, these sentinels
    // will be tightened to exact RawValue asserts. See spec §7 Risk 7.
    [Fact]
    public void Sin_HardCodedSentinels()
    {
        // Sin(0) == 0 exactly
        Assert.Equal(0L, Fix64.Sin(Fix64.Zero).RawValue);
        // Sin(Pi/2) ≈ 1 (LUT precision)
        var sinPiOver2 = Fix64.Sin(Fix64.PiOver2);
        Assert.True(Math.Abs(sinPiOver2.RawValue - Fix64.One.RawValue) < 0x10);
    }

    [Fact]
    public void Cos_HardCodedSentinels()
    {
        // Cos(0) ≈ 1 (LUT precision; Sin(Pi/2) is the LUT entry being read)
        var cosZero = Fix64.Cos(Fix64.Zero);
        Assert.True(Math.Abs(cosZero.RawValue - Fix64.One.RawValue) < 0x10);
        // Cos(Pi/2) ≈ 0
        var cosPiOver2 = Fix64.Cos(Fix64.PiOver2);
        Assert.True(Math.Abs(cosPiOver2.RawValue) < 0x10);
    }

    [Fact]
    public void MulChecked_WithinRange_MatchesOperatorMul()
    {
        Fix64 a = (Fix64)3.5m;
        Fix64 b = (Fix64)4.25m;
        Assert.Equal((a * b).RawValue, Fix64.MulChecked(a, b).RawValue);
    }

    [Fact]
    public void MulChecked_OverflowsFix64_Throws()
    {
        Fix64 big = (Fix64)50000;
        Assert.Throws<OverflowException>(() => Fix64.MulChecked(big, big));
    }

    [Fact]
    public void MulChecked_NegativeOverflow_Throws()
    {
        Fix64 big = (Fix64)50000;
        Fix64 negBig = -big;
        Assert.Throws<OverflowException>(() => Fix64.MulChecked(big, negBig));
    }
}
