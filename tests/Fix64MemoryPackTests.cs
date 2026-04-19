using System;
using System.Linq;
using BetterFixedMath;
using MemoryPack;
using Xunit;

namespace BetterFixedMath.Tests;

public class Fix64MemoryPackTests
{
	public static TheoryData<Fix64> RoundtripCases => new()
	{
		Fix64.Zero,
		Fix64.One,
		Fix64.Pi,
		Fix64.MaxValue,
		Fix64.MinValue,
		Fix64.FromRaw(0x123456789ABCDEF0L),
		Fix64.FromRaw(-1L),
	};

	[Theory]
	[MemberData(nameof(RoundtripCases))]
	public void Serialize_ThenDeserialize_RoundTripsExact(Fix64 value)
	{
		byte[] serialized = MemoryPackSerializer.Serialize(value);
		Fix64 deserialized = MemoryPackSerializer.Deserialize<Fix64>(serialized);
		Assert.Equal(value, deserialized);
	}

	[Theory]
	[MemberData(nameof(RoundtripCases))]
	public void Serialize_Produces8Bytes(Fix64 value)
	{
		byte[] serialized = MemoryPackSerializer.Serialize(value);
		Assert.Equal(8, serialized.Length);
	}

	[Theory]
	[MemberData(nameof(RoundtripCases))]
	public void Serialize_MatchesRawValueLittleEndianBytes(Fix64 value)
	{
		byte[] serialized = MemoryPackSerializer.Serialize(value);
		byte[] expected = BitConverter.GetBytes(value.RawValue);
		Assert.True(BitConverter.IsLittleEndian, "Test requires little-endian platform");
		Assert.True(serialized.SequenceEqual(expected),
			$"serialized = [{string.Join(",", serialized)}], expected = [{string.Join(",", expected)}]");
	}

	[Fact]
	public void Array_RoundTripsElementWise()
	{
		Fix64[] values = [Fix64.Zero, Fix64.One, Fix64.Pi, Fix64.MinValue, Fix64.MaxValue];
		byte[] serialized = MemoryPackSerializer.Serialize(values);
		Fix64[] deserialized = MemoryPackSerializer.Deserialize<Fix64[]>(serialized)!;
		Assert.Equal(values.Length, deserialized.Length);
		for (int i = 0; i < values.Length; i++)
		{
			Assert.Equal(values[i], deserialized[i]);
		}
	}
}
