// submodules/BetterFixedMath.Net/tools/Benchmarks/VectorOpBench.cs
using System.Numerics;
using BenchmarkDotNet.Attributes;
using BetterFixedMath;

namespace BetterFixedMath.Benchmarks;

[MemoryDiagnoser]
public class VectorOpBench
{
	private const int N = 1024;

	private Fix64Vec3[] _fa = null!;
	private Fix64Vec3[] _fb = null!;
	private Vector3[] _da = null!;
	private Vector3[] _db = null!;

	[GlobalSetup]
	public void Setup()
	{
		_fa = new Fix64Vec3[N];
		_fb = new Fix64Vec3[N];
		_da = new Vector3[N];
		_db = new Vector3[N];
		var rng = new System.Random(0xBEEF);
		for (int i = 0; i < N; i++)
		{
			float ax = (float)(rng.NextDouble() * 1000 - 500);
			float ay = (float)(rng.NextDouble() * 1000 - 500);
			float az = (float)(rng.NextDouble() * 1000 - 500);
			float bx = (float)(rng.NextDouble() * 1000 - 500);
			float by = (float)(rng.NextDouble() * 1000 - 500);
			float bz = (float)(rng.NextDouble() * 1000 - 500);
			_fa[i] = new((Fix64)(decimal)ax, (Fix64)(decimal)ay, (Fix64)(decimal)az);
			_fb[i] = new((Fix64)(decimal)bx, (Fix64)(decimal)by, (Fix64)(decimal)bz);
			_da[i] = new(ax, ay, az);
			_db[i] = new(bx, by, bz);
		}
	}

	[Benchmark(Baseline = true)] public Vector3 Double_Add()
	{ var s = Vector3.Zero; for (int i = 0; i < N; i++) s += _da[i] + _db[i]; return s; }
	[Benchmark] public Fix64Vec3 Fix64_Add()
	{ var s = Fix64Vec3.Zero; for (int i = 0; i < N; i++) s += _fa[i] + _fb[i]; return s; }

	[Benchmark] public Vector3 Double_Mul()
	{ var s = Vector3.Zero; for (int i = 0; i < N; i++) s += _da[i] * _db[i]; return s; }
	[Benchmark] public Fix64Vec3 Fix64_Mul()
	{ var s = Fix64Vec3.Zero; for (int i = 0; i < N; i++) s += _fa[i] * _fb[i]; return s; }

	[Benchmark] public float Double_Dot()
	{ float s = 0; for (int i = 0; i < N; i++) s += Vector3.Dot(_da[i], _db[i]); return s; }
	[Benchmark] public Fix64 Fix64_Dot()
	{ Fix64 s = Fix64.Zero; for (int i = 0; i < N; i++) s += Fix64Vec3.Dot(_fa[i], _fb[i]); return s; }

	[Benchmark] public Vector3 Double_Cross()
	{ var s = Vector3.Zero; for (int i = 0; i < N; i++) s += Vector3.Cross(_da[i], _db[i]); return s; }
	[Benchmark] public Fix64Vec3 Fix64_Cross()
	{ var s = Fix64Vec3.Zero; for (int i = 0; i < N; i++) s += Fix64Vec3.Cross(_fa[i], _fb[i]); return s; }

	[Benchmark] public Vector3 Double_Normalize()
	{ var s = Vector3.Zero; for (int i = 0; i < N; i++) s += Vector3.Normalize(_da[i]); return s; }
	[Benchmark] public Fix64Vec3 Fix64_Normalize()
	{ var s = Fix64Vec3.Zero; for (int i = 0; i < N; i++) s += _fa[i].Normalize(); return s; }
}
