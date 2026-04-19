// submodules/BetterFixedMath.Net/tests/DeterminismTests.cs
using System;
using System.Runtime.InteropServices;
using Xunit;

namespace BetterFixedMath.Tests;

/// <summary>
/// Golden-checksum regression: runs a fixed sequence of Fix64 vector/quaternion/transform
/// operations and compares the raw-byte hash against a committed literal.
/// Any bit-drift in any operation fails this test.
///
/// The sequence grows as new types land. The checksum is updated deliberately when
/// the sequence changes; accidental changes (e.g. a Fix64 scalar op drifting) fail the test.
/// </summary>
public class DeterminismTests
{
    private const long PR1_CHECKSUM = -3349467806546541365L;

    [Fact]
    public void Pr1_FixedInputSequence_ProducesGoldenChecksum()
    {
        long actual = ComputePr1Checksum();
        Assert.Equal(PR1_CHECKSUM, actual);
    }

    private static long ComputePr1Checksum()
    {
        // Deterministic pseudo-random Fix64 source: linear congruential on raw bits.
        // No platform PRNG dependency.
        long state = unchecked((long)0xC0FFEE_DEADBEEF);
        Fix64 NextFix()
        {
            state = unchecked(state * 6364136223846793005L + 1442695040888963407L);
            // Constrain to ±1000 to keep operations away from overflow
            long raw = state % (1000L << 32);
            return Fix64.FromRaw(raw);
        }

        long sum = 0;

        // Fix64Wide operations
        for (int i = 0; i < 64; i++)
        {
            Fix64Wide w = (Fix64Wide)NextFix() * (Fix64Wide)NextFix() + (Fix64Wide)NextFix();
            sum = unchecked(sum * 31 + (long)(w.RawValue & (Int128)long.MaxValue));
        }

        // Fix64Vec2 arithmetic + dot/length/cross/normalize
        for (int i = 0; i < 64; i++)
        {
            var a = new Fix64Vec2(NextFix(), NextFix());
            var b = new Fix64Vec2(NextFix(), NextFix());
            sum = unchecked(sum * 31 + (a + b).X.RawValue);
            sum = unchecked(sum * 31 + (a - b).Y.RawValue);
            sum = unchecked(sum * 31 + Fix64Vec2.Dot(a, b).RawValue);
            sum = unchecked(sum * 31 + a.LengthSquaredWide().ToFix64Saturating().RawValue);
        }

        // Fix64Vec3 arithmetic + cross/length/normalize
        for (int i = 0; i < 64; i++)
        {
            var a = new Fix64Vec3(NextFix(), NextFix(), NextFix());
            var b = new Fix64Vec3(NextFix(), NextFix(), NextFix());
            sum = unchecked(sum * 31 + (a + b).X.RawValue);
            sum = unchecked(sum * 31 + Fix64Vec3.Cross(a, b).Z.RawValue);
            sum = unchecked(sum * 31 + Fix64Vec3.Dot(a, b).RawValue);
            sum = unchecked(sum * 31 + a.LengthSquaredWide().ToFix64Saturating().RawValue);
        }

        return sum;
    }

    /// <summary>
    /// Diagnostic helper: run this test once to print the current checksum, then paste
    /// the printed value into PR1_CHECKSUM above. Commit the updated checksum as part of
    /// the task that changes the sequence.
    /// </summary>
    [Fact(Skip = "Run manually to regenerate the checksum literal.")]
    public void Pr1_PrintCurrentChecksum()
    {
        long actual = ComputePr1Checksum();
        Assert.Fail($"Current PR1 checksum = {actual}L");
    }

    private const long PR2_CHECKSUM = -367968914177825645L;

    [Fact]
    public void Pr2_FixedInputSequence_ProducesGoldenChecksum()
    {
        long actual = ComputePr2Checksum();
        Assert.Equal(PR2_CHECKSUM, actual);
    }

    private static long ComputePr2Checksum()
    {
        long state = unchecked((long)0xFEEDFACE_CAFEBABE);
        Fix64 NextFix()
        {
            state = unchecked(state * 6364136223846793005L + 1442695040888963407L);
            long raw = state % (10L << 32);  // ±10 range to keep quaternions well-behaved
            return Fix64.FromRaw(raw);
        }

        long sum = 0;

        // Fix64Vec4
        for (int i = 0; i < 64; i++)
        {
            var a = new Fix64Vec4(NextFix(), NextFix(), NextFix(), NextFix());
            var b = new Fix64Vec4(NextFix(), NextFix(), NextFix(), NextFix());
            sum = unchecked(sum * 31 + (a + b).X.RawValue);
            sum = unchecked(sum * 31 + (a * b).W.RawValue);
            sum = unchecked(sum * 31 + Fix64Vec4.Dot(a, b).RawValue);
        }

        // Fix64Quaternion base surface
        for (int i = 0; i < 32; i++)
        {
            var axis = new Fix64Vec3(NextFix(), NextFix(), NextFix());
            if (axis.LengthSquared() == Fix64.Zero) continue;
            axis = axis.Normalize();
            Fix64 angle = NextFix();
            var q = Fix64Quaternion.FromAxisAngle(axis, angle);
            var v = new Fix64Vec3(NextFix(), NextFix(), NextFix());
            var rotated = q.Rotate(v);
            sum = unchecked(sum * 31 + q.X.RawValue);
            sum = unchecked(sum * 31 + q.W.RawValue);
            sum = unchecked(sum * 31 + rotated.X.RawValue);
            sum = unchecked(sum * 31 + rotated.Z.RawValue);
            // Quaternion composition
            var q2 = Fix64Quaternion.FromAxisAngle(Fix64Vec3.UnitZ, NextFix());
            var composed = q * q2;
            sum = unchecked(sum * 31 + composed.W.RawValue);
        }

        return sum;
    }

    [Fact(Skip = "Run manually to regenerate the PR2 checksum literal.")]
    public void Pr2_PrintCurrentChecksum()
    {
        long actual = ComputePr2Checksum();
        Assert.Fail($"Current PR2 checksum = {actual}L");
    }
}
