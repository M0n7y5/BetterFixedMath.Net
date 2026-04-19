// submodules/BetterFixedMath.Net/tools/Benchmarks/HelperBench.cs
using System;
using BenchmarkDotNet.Attributes;

namespace BetterFixedMath.Benchmarks;

[MemoryDiagnoser]
public class HelperBench
{
	private Fix64[] _a = null!;
	private Fix64[] _b = null!;
	private Fix64[] _t = null!;

	[Params(1024)]
	public int N { get; set; }

	[GlobalSetup]
	public void Setup()
	{
		var rng = new Random(0xBEEF);
		_a = new Fix64[N];
		_b = new Fix64[N];
		_t = new Fix64[N];
		for (int i = 0; i < N; i++)
		{
			_a[i] = (Fix64)((rng.NextDouble() - 0.5) * 1000.0);
			_b[i] = (Fix64)((rng.NextDouble() - 0.5) * 1000.0);
			_t[i] = (Fix64)rng.NextDouble();
		}
	}

	[Benchmark]
	public Fix64 Min() { var acc = Fix64.MaxValue; for (int i = 0; i < N; i++) acc = Fix64.Min(acc, _a[i]); return acc; }

	[Benchmark]
	public Fix64 Max() { var acc = Fix64.MinValue; for (int i = 0; i < N; i++) acc = Fix64.Max(acc, _a[i]); return acc; }

	[Benchmark]
	public Fix64 Clamp() { var acc = Fix64.Zero; for (int i = 0; i < N; i++) acc += Fix64.Clamp(_a[i], -Fix64.One, Fix64.One); return acc; }

	[Benchmark]
	public Fix64 Lerp() { var acc = Fix64.Zero; for (int i = 0; i < N; i++) acc += Fix64.Lerp(_a[i], _b[i], _t[i]); return acc; }

	[Benchmark]
	public Fix64 SmoothStep() { var acc = Fix64.Zero; for (int i = 0; i < N; i++) acc += Fix64.SmoothStep(_a[i], _b[i], _t[i]); return acc; }
}
