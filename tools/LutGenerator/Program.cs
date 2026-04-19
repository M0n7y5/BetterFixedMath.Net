using System;
using System.IO;
using BetterFixedMath;

namespace BetterFixedMath.Tools.LutGenerator;

internal static class Program
{
    private const int LutSize = (int)(0x1921FB544L >> 15); // matches Fix64.LUT_SIZE

    internal static int Main(string[] args)
    {
        var outputDir = args.Length > 0 ? args[0] : Directory.GetCurrentDirectory();
        Directory.CreateDirectory(outputDir);

        GenerateSinLut(Path.Combine(outputDir, "Fix64.SinLut.cs"));
        GenerateTanLut(Path.Combine(outputDir, "Fix64.TanLut.cs"));

        Console.WriteLine($"LUTs written to {outputDir}");
        return 0;
    }

    private static void GenerateSinLut(string path)
    {
        using var writer = new StreamWriter(path);
        writer.Write(
@"namespace BetterFixedMath
{
    partial struct Fix64
    {
        public static readonly long[] SinLut = new[]
        {");
        int lineCounter = 0;
        for (int i = 0; i < LutSize; ++i)
        {
            var angle = i * Math.PI * 0.5 / (LutSize - 1);
            if (lineCounter++ % 8 == 0)
            {
                writer.WriteLine();
                writer.Write("            ");
            }
            var sin = Math.Sin(angle);
            var rawValue = ((Fix64)sin).RawValue;
            writer.Write($"0x{rawValue:X}L, ");
        }
        writer.Write(
@"
        };
    }
}");
    }

    private static void GenerateTanLut(string path)
    {
        using var writer = new StreamWriter(path);
        writer.Write(
@"namespace BetterFixedMath
{
    partial struct Fix64
    {
        public static readonly long[] TanLut = new[]
        {");
        int lineCounter = 0;
        var maxValueDouble = (double)Fix64.MaxValue;
        for (int i = 0; i < LutSize; ++i)
        {
            var angle = i * Math.PI * 0.5 / (LutSize - 1);
            if (lineCounter++ % 8 == 0)
            {
                writer.WriteLine();
                writer.Write("            ");
            }
            var tan = Math.Tan(angle);
            if (tan > maxValueDouble || tan < 0.0)
            {
                tan = maxValueDouble;
            }
            var rawValue = (((decimal)tan > (decimal)Fix64.MaxValue || tan < 0.0) ? Fix64.MaxValue : (Fix64)tan).RawValue;
            writer.Write($"0x{rawValue:X}L, ");
        }
        writer.Write(
@"
        };
    }
}");
    }
}
