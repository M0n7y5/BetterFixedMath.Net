// submodules/BetterFixedMath.Net/tools/Benchmarks/GenericMathBench.cs
using System;
using System.Numerics;
using BenchmarkDotNet.Attributes;

namespace BetterFixedMath.Benchmarks;

[MemoryDiagnoser]
public class GenericMathBench
{
	private Fix64[] _a = null!;
	private Fix64[] _b = null!;

	[Params(1024)]
	public int N { get; set; }

	[GlobalSetup]
	public void Setup()
	{
		var rng = new Random(0xBEEF);
		_a = new Fix64[N];
		_b = new Fix64[N];
		for (int i = 0; i < N; i++)
		{
			_a[i] = (Fix64)((rng.NextDouble() - 0.5) * 1000.0);
			_b[i] = (Fix64)((rng.NextDouble() - 0.5) * 1000.0);
		}
	}

	private static T GenericAdd<T>(T a, T b) where T : INumber<T> => a + b;

	[Benchmark(Baseline = true)]
	public Fix64 Direct_Add()
	{
		var acc = Fix64.Zero;
		for (int i = 0; i < N; i++) acc += _a[i] + _b[i];
		return acc;
	}

	[Benchmark]
	public Fix64 Generic_Add_Via_INumber()
	{
		var acc = Fix64.Zero;
		for (int i = 0; i < N; i++) acc += GenericAdd(_a[i], _b[i]);
		return acc;
	}
}
