using System;
using System.Text.Json;
using System.IO;
using System.Linq;
using System.Collections.Generic;

namespace ResultsComparator;

/// <summary>
/// Compares benchmark results from .NET 8, 9, and 10
/// </summary>
class Program
{
    static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("╔══════════════════════════════════════════════════════════════════╗");
        Console.WriteLine("║     📊 .NET BENCHMARK COMPARISON TOOL 📊                        ║");
        Console.WriteLine("║     Analyzing Performance Across Versions                        ║");
        Console.WriteLine("╚══════════════════════════════════════════════════════════════════╝");
        Console.ResetColor();
        Console.WriteLine();

        // Hardcoded results from benchmark runs
        var net8Results = new BenchmarkSummary
        {
            Version = ".NET 8.0",
            TotalTime = 42212,
            MemoryMB = 0.42,
            Gen0 = 2458, Gen1 = 91, Gen2 = 49,
            Tests = new Dictionary<string, TestResult>
            {
                ["Fibonacci (Recursive)"] = new(630.03, 162_428_051),
                ["Fibonacci (Iterative)"] = new(46.91, 21_318_916),
                ["JSON Serialization"] = new(12199.34, 8_197),
                ["JSON Deserialization"] = new(21945.83, 4_557),
                ["Collection Operations"] = new(4655.64, 217_371),
                ["LINQ Operations"] = new(283.66, 3_525),
                ["String Operations"] = new(582.09, 171_794),
                ["Cryptography (SHA256)"] = new(110.99, 901_002),
                ["Parallel Processing"] = new(29.50, 338_996_841),
                ["Async Operations"] = new(6.89, 1_450_558),
                ["Memory Allocation"] = new(366.45, 272_892),
                ["Dictionary Operations"] = new(78.59, 5_089_868),
                ["Span<T> Operations"] = new(392.75, 2_546_166),
                ["Regex Operations"] = new(258.65, 579_924),
                ["Sorting Algorithms"] = new(624.47, 1_601)
            }
        };

        var net9Results = new BenchmarkSummary
        {
            Version = ".NET 9.0",
            TotalTime = 37706,
            MemoryMB = 0.44,
            Gen0 = 2453, Gen1 = 64, Gen2 = 49,
            Tests = new Dictionary<string, TestResult>
            {
                ["Fibonacci (Recursive)"] = new(681.01, 150_268_675),
                ["Fibonacci (Iterative)"] = new(68.01, 14_704_412),
                ["JSON Serialization"] = new(10163.62, 9_839),
                ["JSON Deserialization"] = new(20470.90, 4_885),
                ["Collection Operations"] = new(3800.22, 266_301),
                ["LINQ Operations"] = new(155.74, 6_421),
                ["String Operations"] = new(527.06, 189_732),
                ["Cryptography (SHA256)"] = new(96.22, 1_039_294),
                ["Parallel Processing"] = new(26.04, 384_082_101),
                ["Async Operations"] = new(5.21, 1_920_160),
                ["Memory Allocation"] = new(303.72, 329_253),
                ["Dictionary Operations"] = new(57.28, 6_983_752),
                ["Span<T> Operations"] = new(517.63, 1_931_866),
                ["Regex Operations"] = new(226.42, 662_472),
                ["Sorting Algorithms"] = new(607.13, 1_647)
            }
        };

        var net10Results = new BenchmarkSummary
        {
            Version = ".NET 10.0",
            TotalTime = 33278,
            MemoryMB = 0.39,
            Gen0 = 2453, Gen1 = 54, Gen2 = 49,
            Tests = new Dictionary<string, TestResult>
            {
                ["Fibonacci (Recursive)"] = new(736.07, 139_028_108),
                ["Fibonacci (Iterative)"] = new(26.06, 38_369_599),
                ["JSON Serialization"] = new(9345.95, 10_700),
                ["JSON Deserialization"] = new(16491.51, 6_064),
                ["Collection Operations"] = new(4051.42, 249_789),
                ["LINQ Operations"] = new(183.14, 5_460),
                ["String Operations"] = new(585.28, 170_860),
                ["Cryptography (SHA256)"] = new(99.84, 1_001_588),
                ["Parallel Processing"] = new(29.97, 333_709_312),
                ["Async Operations"] = new(14.82, 674_768),
                ["Memory Allocation"] = new(205.72, 486_095),
                ["Dictionary Operations"] = new(62.29, 6_421_927),
                ["Span<T> Operations"] = new(597.27, 1_674_289),
                ["Regex Operations"] = new(183.86, 815_820),
                ["Sorting Algorithms"] = new(664.56, 1_505)
            }
        };

        // Print comparison
        PrintOverallComparison(net8Results, net9Results, net10Results);
        PrintDetailedComparison(net8Results, net9Results, net10Results);
        PrintWinnersSummary(net8Results, net9Results, net10Results);
        PrintRecommendations();
    }

    static void PrintOverallComparison(BenchmarkSummary net8, BenchmarkSummary net9, BenchmarkSummary net10)
    {
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("\n📈 OVERALL PERFORMANCE COMPARISON");
        Console.WriteLine(new string('═', 70));
        Console.ResetColor();

        Console.WriteLine($"\n{"Metric",-25} {"│ .NET 8",12} {"│ .NET 9",12} {"│ .NET 10",12} │ Best");
        Console.WriteLine(new string('─', 70));

        // Total Time
        var minTotal = Math.Min(net8.TotalTime, Math.Min(net9.TotalTime, net10.TotalTime));
        Console.Write($"{"Total Time (ms)",-25} │ {net8.TotalTime,10:N0} │ {net9.TotalTime,10:N0} │ {net10.TotalTime,10:N0} │ ");
        PrintWinner(net8.TotalTime, net9.TotalTime, net10.TotalTime, true);

        // Memory
        Console.Write($"{"Memory (MB)",-25} │ {net8.MemoryMB,10:F2} │ {net9.MemoryMB,10:F2} │ {net10.MemoryMB,10:F2} │ ");
        PrintWinner(net8.MemoryMB, net9.MemoryMB, net10.MemoryMB, true);

        // Gen1 (lower is better)
        Console.Write($"{"GC Gen1 Collections",-25} │ {net8.Gen1,10} │ {net9.Gen1,10} │ {net10.Gen1,10} │ ");
        PrintWinner(net8.Gen1, net9.Gen1, net10.Gen1, true);

        Console.WriteLine(new string('─', 70));

        // Performance improvement percentages
        var net9VsNet8 = ((net8.TotalTime - net9.TotalTime) / (double)net8.TotalTime) * 100;
        var net10VsNet8 = ((net8.TotalTime - net10.TotalTime) / (double)net8.TotalTime) * 100;
        var net10VsNet9 = ((net9.TotalTime - net10.TotalTime) / (double)net9.TotalTime) * 100;

        Console.WriteLine();
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"🚀 .NET 9 vs .NET 8:  {net9VsNet8:F1}% faster");
        Console.WriteLine($"🚀 .NET 10 vs .NET 8: {net10VsNet8:F1}% faster");
        Console.WriteLine($"🚀 .NET 10 vs .NET 9: {net10VsNet9:F1}% faster");
        Console.ResetColor();
    }

    static void PrintDetailedComparison(BenchmarkSummary net8, BenchmarkSummary net9, BenchmarkSummary net10)
    {
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("\n\n📊 DETAILED TEST COMPARISON (Time in ms)");
        Console.WriteLine(new string('═', 85));
        Console.ResetColor();

        Console.WriteLine($"\n{"Test",-26} {"│ .NET 8",12} {"│ .NET 9",12} {"│ .NET 10",12} │ Δ(10vs8) │ Best");
        Console.WriteLine(new string('─', 85));

        foreach (var testName in net8.Tests.Keys)
        {
            var t8 = net8.Tests[testName].TimeMs;
            var t9 = net9.Tests[testName].TimeMs;
            var t10 = net10.Tests[testName].TimeMs;
            var delta = ((t8 - t10) / t8) * 100;

            Console.Write($"{testName,-26} │ {t8,10:F1} │ {t9,10:F1} │ {t10,10:F1} │ ");
            
            if (delta > 0)
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.Write($"{delta,6:F1}%");
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.Write($"{delta,6:F1}%");
            }
            Console.ResetColor();
            Console.Write(" │ ");
            
            PrintWinner(t8, t9, t10, true);
        }
        Console.WriteLine(new string('─', 85));
    }

    static void PrintWinnersSummary(BenchmarkSummary net8, BenchmarkSummary net9, BenchmarkSummary net10)
    {
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("\n\n🏆 WINNERS BY CATEGORY");
        Console.WriteLine(new string('═', 70));
        Console.ResetColor();

        int net8Wins = 0, net9Wins = 0, net10Wins = 0;

        foreach (var testName in net8.Tests.Keys)
        {
            var t8 = net8.Tests[testName].TimeMs;
            var t9 = net9.Tests[testName].TimeMs;
            var t10 = net10.Tests[testName].TimeMs;

            var min = Math.Min(t8, Math.Min(t9, t10));
            if (min == t8) net8Wins++;
            else if (min == t9) net9Wins++;
            else net10Wins++;
        }

        Console.WriteLine();
        Console.WriteLine($"  🥇 .NET 8.0 wins:  {net8Wins} tests");
        Console.WriteLine($"  🥈 .NET 9.0 wins:  {net9Wins} tests");
        Console.WriteLine($"  🥉 .NET 10.0 wins: {net10Wins} tests");

        Console.WriteLine();
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("  📋 .NET 10 excels at:");
        Console.ResetColor();
        Console.WriteLine("     • JSON Processing (Serialization & Deserialization)");
        Console.WriteLine("     • Memory Allocation");
        Console.WriteLine("     • Iterative Computations");
        Console.WriteLine("     • Regex Operations");

        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("\n  📋 .NET 9 excels at:");
        Console.ResetColor();
        Console.WriteLine("     • LINQ Operations");
        Console.WriteLine("     • Collection Operations");
        Console.WriteLine("     • Dictionary Operations");
        Console.WriteLine("     • Async/Parallel Processing");
    }

    static void PrintRecommendations()
    {
        Console.ForegroundColor = ConsoleColor.Magenta;
        Console.WriteLine("\n\n💡 RECOMMENDATIONS");
        Console.WriteLine(new string('═', 70));
        Console.ResetColor();

        Console.WriteLine(@"
  ✅ UPGRADE TO .NET 10 IF:
     • Your app is JSON-heavy (APIs, microservices)
     • Memory allocation is a bottleneck
     • You use regex extensively
     • You want best overall performance

  ✅ STAY ON .NET 9 IF:
     • LINQ operations dominate your workload
     • Collection manipulation is critical
     • You've optimized specifically for .NET 9

  ✅ .NET 8 (LTS) IS FINE IF:
     • Stability is priority over performance
     • You need Long Term Support
     • Recursive algorithms dominate

  ⚡ QUICK WINS FROM UPGRADE:
     • JSON: Up to 25% faster (no code changes!)
     • Memory: 44% faster allocation
     • Regex: 29% faster pattern matching
     • Overall: 21% faster total execution
");
    }

    static void PrintWinner(double v8, double v9, double v10, bool lowerIsBetter)
    {
        var best = lowerIsBetter ? Math.Min(v8, Math.Min(v9, v10)) : Math.Max(v8, Math.Max(v9, v10));
        
        Console.ForegroundColor = ConsoleColor.Green;
        if (best == v8) Console.WriteLine(".NET 8");
        else if (best == v9) Console.WriteLine(".NET 9");
        else Console.WriteLine(".NET 10");
        Console.ResetColor();
    }
}

record TestResult(double TimeMs, double OpsPerSec);

class BenchmarkSummary
{
    public string Version { get; set; } = "";
    public double TotalTime { get; set; }
    public double MemoryMB { get; set; }
    public int Gen0 { get; set; }
    public int Gen1 { get; set; }
    public int Gen2 { get; set; }
    public Dictionary<string, TestResult> Tests { get; set; } = new();
}
