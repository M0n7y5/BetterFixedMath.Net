// submodules/BetterFixedMath.Net/tools/Benchmarks/TrigBench.cs
using System;
using BenchmarkDotNet.Attributes;

namespace BetterFixedMath.Benchmarks;

[MemoryDiagnoser]
public class TrigBench
{
	private Fix64[] _fix = null!;
	private double[] _dbl = null!;

	[Params(1024)]
	public int N { get; set; }

	[GlobalSetup]
	public void Setup()
	{
		var rng = new Random(0xBEEF);
		_fix = new Fix64[N];
		_dbl = new double[N];
		for (int i = 0; i < N; i++)
		{
			double a = (rng.NextDouble() - 0.5) * Math.PI;
			_dbl[i] = a;
			_fix[i] = (Fix64)a;
		}
	}

	[Benchmark(Baseline = true)]
	public double Double_Sin() { double acc = 0; for (int i = 0; i < N; i++) acc += Math.Sin(_dbl[i]); return acc; }

	[Benchmark]
	public Fix64 Fix64_Sin() { var acc = Fix64.Zero; for (int i = 0; i < N; i++) acc += Fix64.Sin(_fix[i]); return acc; }

	[Benchmark]
	public double Double_Cos() { double acc = 0; for (int i = 0; i < N; i++) acc += Math.Cos(_dbl[i]); return acc; }

	[Benchmark]
	public Fix64 Fix64_Cos() { var acc = Fix64.Zero; for (int i = 0; i < N; i++) acc += Fix64.Cos(_fix[i]); return acc; }

	[Benchmark]
	public double Double_Tan() { double acc = 0; for (int i = 0; i < N; i++) acc += Math.Tan(_dbl[i]); return acc; }

	[Benchmark]
	public Fix64 Fix64_Tan() { var acc = Fix64.Zero; for (int i = 0; i < N; i++) acc += Fix64.Tan(_fix[i]); return acc; }

	[Benchmark]
	public double Double_Atan2() { double acc = 0; for (int i = 0; i < N; i++) acc += Math.Atan2(_dbl[i], _dbl[(i + 1) % N]); return acc; }

	[Benchmark]
	public Fix64 Fix64_Atan2() { var acc = Fix64.Zero; for (int i = 0; i < N; i++) acc += Fix64.Atan2(_fix[i], _fix[(i + 1) % N]); return acc; }
}
