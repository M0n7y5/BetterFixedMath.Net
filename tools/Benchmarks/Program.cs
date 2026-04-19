// submodules/BetterFixedMath.Net/tools/Benchmarks/Program.cs
using BenchmarkDotNet.Running;

namespace BetterFixedMath.Benchmarks;

internal static class Program
{
	private static void Main(string[] args)
	{
		BenchmarkSwitcher.FromAssembly(typeof(Program).Assembly).Run(args);
	}
}
