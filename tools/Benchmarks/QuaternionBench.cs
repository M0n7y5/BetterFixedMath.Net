// submodules/BetterFixedMath.Net/tools/Benchmarks/QuaternionBench.cs
using System.Numerics;
using BenchmarkDotNet.Attributes;
using BetterFixedMath;

namespace BetterFixedMath.Benchmarks;

[MemoryDiagnoser]
public class QuaternionBench
{
	private const int N = 1024;

	private Fix64Quaternion[] _fqa = null!;
	private Fix64Quaternion[] _fqb = null!;
	private Fix64Vec3[] _fv = null!;
	private Quaternion[] _dqa = null!;
	private Quaternion[] _dqb = null!;
	private Vector3[] _dv = null!;

	[GlobalSetup]
	public void Setup()
	{
		_fqa = new Fix64Quaternion[N];
		_fqb = new Fix64Quaternion[N];
		_fv = new Fix64Vec3[N];
		_dqa = new Quaternion[N];
		_dqb = new Quaternion[N];
		_dv = new Vector3[N];
		var rng = new System.Random(0xBEEF);
		for (int i = 0; i < N; i++)
		{
			float ang1 = (float)(rng.NextDouble() * 2 - 1);
			float ang2 = (float)(rng.NextDouble() * 2 - 1);
			float vx = (float)(rng.NextDouble() * 10 - 5);
			float vy = (float)(rng.NextDouble() * 10 - 5);
			float vz = (float)(rng.NextDouble() * 10 - 5);

			_fqa[i] = Fix64Quaternion.FromAxisAngle(Fix64Vec3.UnitY, (Fix64)(decimal)ang1);
			_fqb[i] = Fix64Quaternion.FromAxisAngle(Fix64Vec3.UnitZ, (Fix64)(decimal)ang2);
			_fv[i] = new((Fix64)(decimal)vx, (Fix64)(decimal)vy, (Fix64)(decimal)vz);
			_dqa[i] = Quaternion.CreateFromAxisAngle(Vector3.UnitY, ang1);
			_dqb[i] = Quaternion.CreateFromAxisAngle(Vector3.UnitZ, ang2);
			_dv[i] = new(vx, vy, vz);
		}
	}

	[Benchmark(Baseline = true)] public Quaternion Double_Mul()
	{ var s = Quaternion.Identity; for (int i = 0; i < N; i++) s = _dqa[i] * _dqb[i]; return s; }
	[Benchmark] public Fix64Quaternion Fix64_Mul()
	{ var s = Fix64Quaternion.Identity; for (int i = 0; i < N; i++) s = _fqa[i] * _fqb[i]; return s; }

	[Benchmark] public Vector3 Double_Rotate()
	{ var s = Vector3.Zero; for (int i = 0; i < N; i++) s += Vector3.Transform(_dv[i], _dqa[i]); return s; }
	[Benchmark] public Fix64Vec3 Fix64_Rotate()
	{ var s = Fix64Vec3.Zero; for (int i = 0; i < N; i++) s += _fqa[i].Rotate(_fv[i]); return s; }

	[Benchmark] public Quaternion Double_Slerp()
	{ var s = Quaternion.Identity; for (int i = 0; i < N; i++) s = Quaternion.Slerp(_dqa[i], _dqb[i], 0.5f); return s; }
	[Benchmark] public Fix64Quaternion Fix64_Slerp()
	{ var s = Fix64Quaternion.Identity; for (int i = 0; i < N; i++) s = Fix64Quaternion.Slerp(_fqa[i], _fqb[i], (Fix64)0.5m); return s; }

	[Benchmark] public Fix64Quaternion Fix64_Nlerp()
	{ var s = Fix64Quaternion.Identity; for (int i = 0; i < N; i++) s = Fix64Quaternion.Nlerp(_fqa[i], _fqb[i], (Fix64)0.5m); return s; }
}
