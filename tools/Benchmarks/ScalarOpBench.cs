// submodules/BetterFixedMath.Net/tools/Benchmarks/ScalarOpBench.cs
using System;
using BenchmarkDotNet.Attributes;

namespace BetterFixedMath.Benchmarks;

[MemoryDiagnoser]
public class ScalarOpBench
{
	private Fix64[] _fixA = null!;
	private Fix64[] _fixB = null!;
	private double[] _dblA = null!;
	private double[] _dblB = null!;

	[Params(1024)]
	public int N { get; set; }

	[GlobalSetup]
	public void Setup()
	{
		var rng = new Random(0xBEEF);
		_fixA = new Fix64[N];
		_fixB = new Fix64[N];
		_dblA = new double[N];
		_dblB = new double[N];
		for (int i = 0; i < N; i++)
		{
			double a = (rng.NextDouble() - 0.5) * 1000.0;
			double b = (rng.NextDouble() - 0.5) * 1000.0 + 0.001;
			_dblA[i] = a;
			_dblB[i] = b;
			_fixA[i] = (Fix64)a;
			_fixB[i] = (Fix64)b;
		}
	}

	[Benchmark(Baseline = true)]
	public double Double_Add()
	{
		double acc = 0;
		for (int i = 0; i < N; i++) acc += _dblA[i] + _dblB[i];
		return acc;
	}

	[Benchmark]
	public Fix64 Fix64_Add()
	{
		var acc = Fix64.Zero;
		for (int i = 0; i < N; i++) acc += _fixA[i] + _fixB[i];
		return acc;
	}

	[Benchmark]
	public double Double_Mul()
	{
		double acc = 0;
		for (int i = 0; i < N; i++) acc += _dblA[i] * _dblB[i];
		return acc;
	}

	[Benchmark]
	public Fix64 Fix64_Mul()
	{
		var acc = Fix64.Zero;
		for (int i = 0; i < N; i++) acc += _fixA[i] * _fixB[i];
		return acc;
	}

	[Benchmark]
	public double Double_Div()
	{
		double acc = 0;
		for (int i = 0; i < N; i++) acc += _dblA[i] / _dblB[i];
		return acc;
	}

	[Benchmark]
	public Fix64 Fix64_Div()
	{
		var acc = Fix64.Zero;
		for (int i = 0; i < N; i++) acc += _fixA[i] / _fixB[i];
		return acc;
	}

	[Benchmark]
	public double Double_Sqrt()
	{
		double acc = 0;
		for (int i = 0; i < N; i++) acc += Math.Sqrt(Math.Abs(_dblA[i]));
		return acc;
	}

	[Benchmark]
	public Fix64 Fix64_Sqrt()
	{
		var acc = Fix64.Zero;
		for (int i = 0; i < N; i++) acc += Fix64.Sqrt(Fix64.Abs(_fixA[i]));
		return acc;
	}
}
