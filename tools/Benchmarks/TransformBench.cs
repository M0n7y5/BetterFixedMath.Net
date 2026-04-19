// submodules/BetterFixedMath.Net/tools/Benchmarks/TransformBench.cs
using System.Numerics;
using BenchmarkDotNet.Attributes;
using BetterFixedMath;

namespace BetterFixedMath.Benchmarks;

[MemoryDiagnoser]
public class TransformBench
{
	private const int N = 1024;

	private Fix64Transform3D[] _ft = null!;
	private Fix64Vec3[] _fp = null!;
	private Matrix4x4[] _dm = null!;
	private Vector3[] _dp = null!;

	[GlobalSetup]
	public void Setup()
	{
		_ft = new Fix64Transform3D[N];
		_fp = new Fix64Vec3[N];
		_dm = new Matrix4x4[N];
		_dp = new Vector3[N];
		var rng = new System.Random(0xBEEF);
		for (int i = 0; i < N; i++)
		{
			float ox = (float)(rng.NextDouble() * 100 - 50);
			float oy = (float)(rng.NextDouble() * 100 - 50);
			float oz = (float)(rng.NextDouble() * 100 - 50);
			float ang = (float)(rng.NextDouble() * 2 - 1);
			float px = (float)(rng.NextDouble() * 10 - 5);
			float py = (float)(rng.NextDouble() * 10 - 5);
			float pz = (float)(rng.NextDouble() * 10 - 5);

			_ft[i] = new(
				new Fix64Vec3((Fix64)(decimal)ox, (Fix64)(decimal)oy, (Fix64)(decimal)oz),
				Fix64Quaternion.FromAxisAngle(Fix64Vec3.UnitY, (Fix64)(decimal)ang),
				Fix64Vec3.One);
			_fp[i] = new((Fix64)(decimal)px, (Fix64)(decimal)py, (Fix64)(decimal)pz);

			_dm[i] =
				Matrix4x4.CreateFromQuaternion(Quaternion.CreateFromAxisAngle(Vector3.UnitY, ang)) *
				Matrix4x4.CreateTranslation(ox, oy, oz);
			_dp[i] = new(px, py, pz);
		}
	}

	[Benchmark(Baseline = true)] public Vector3 Double_TransformPoint()
	{ var s = Vector3.Zero; for (int i = 0; i < N; i++) s += Vector3.Transform(_dp[i], _dm[i]); return s; }
	[Benchmark] public Fix64Vec3 Fix64_TransformPoint()
	{ var s = Fix64Vec3.Zero; for (int i = 0; i < N; i++) s += _ft[i].TransformPoint(_fp[i]); return s; }

	[Benchmark] public Matrix4x4 Double_Compose()
	{ var s = Matrix4x4.Identity; for (int i = 1; i < N; i++) s = _dm[i - 1] * _dm[i]; return s; }
	[Benchmark] public Fix64Transform3D Fix64_Compose()
	{ var s = Fix64Transform3D.Identity; for (int i = 1; i < N; i++) s = _ft[i - 1] * _ft[i]; return s; }
}
