using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Collections.Concurrent;
using System.Runtime.InteropServices;
using System.Runtime.CompilerServices;

namespace PerformanceTest;

/// <summary>
/// Comprehensive .NET Performance Benchmark Suite
/// Tests: CPU, Memory, JSON, Collections, Async, Cryptography, LINQ, GC
/// </summary>
public class Program
{
    private const int WarmupIterations = 3;
    private const string Version = "NET 8.0";
    
    public static async Task Main(string[] args)
    {
        Console.OutputEncoding = Encoding.UTF8;
        PrintHeader();
        
        var results = new BenchmarkResults { DotNetVersion = Version };
        
        // Warm-up phase
        Console.WriteLine("🔥 Warming up JIT compiler...\n");
        for (int i = 0; i < WarmupIterations; i++)
        {
            _ = Fibonacci(30);
            _ = JsonSerializer.Serialize(new TestData());
        }
        GC.Collect();
        GC.WaitForPendingFinalizers();
        GC.Collect();
        
        // Run all benchmarks
        results.FibonacciResult = await RunBenchmarkAsync("Fibonacci (Recursive)", TestFibonacci);
        results.FibonacciIterativeResult = await RunBenchmarkAsync("Fibonacci (Iterative)", TestFibonacciIterative);
        results.JsonSerializationResult = await RunBenchmarkAsync("JSON Serialization", TestJsonSerialization);
        results.JsonDeserializationResult = await RunBenchmarkAsync("JSON Deserialization", TestJsonDeserialization);
        results.CollectionOperationsResult = await RunBenchmarkAsync("Collection Operations", TestCollectionOperations);
        results.LinqOperationsResult = await RunBenchmarkAsync("LINQ Operations", TestLinqOperations);
        results.StringOperationsResult = await RunBenchmarkAsync("String Operations", TestStringOperations);
        results.CryptographyResult = await RunBenchmarkAsync("Cryptography (SHA256)", TestCryptography);
        results.ParallelProcessingResult = await RunBenchmarkAsync("Parallel Processing", TestParallelProcessing);
        results.AsyncOperationsResult = await RunBenchmarkAsync("Async Operations", TestAsyncOperations);
        results.MemoryAllocationResult = await RunBenchmarkAsync("Memory Allocation", TestMemoryAllocation);
        results.DictionaryOperationsResult = await RunBenchmarkAsync("Dictionary Operations", TestDictionaryOperations);
        results.SpanOperationsResult = await RunBenchmarkAsync("Span<T> Operations", TestSpanOperations);
        results.RegexOperationsResult = await RunBenchmarkAsync("Regex Operations", TestRegexOperations);
        results.SortingResult = await RunBenchmarkAsync("Sorting Algorithms", TestSorting);
        
        // Memory and GC stats
        results.TotalMemoryBytes = GC.GetTotalMemory(true);
        results.Gen0Collections = GC.CollectionCount(0);
        results.Gen1Collections = GC.CollectionCount(1);
        results.Gen2Collections = GC.CollectionCount(2);
        
        PrintSummary(results);
        await SaveResultsAsync(results);
    }

    private static void PrintHeader()
    {
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("╔══════════════════════════════════════════════════════════════════╗");
        Console.WriteLine("║     🚀 .NET PERFORMANCE BENCHMARK SUITE 🚀                      ║");
        Console.WriteLine("║     Comprehensive Testing for .NET 8 / 9 / 10                   ║");
        Console.WriteLine("╚══════════════════════════════════════════════════════════════════╝");
        Console.ResetColor();
        Console.WriteLine();
        Console.WriteLine($"📌 Runtime: {RuntimeInformation.FrameworkDescription}");
        Console.WriteLine($"📌 OS: {RuntimeInformation.OSDescription}");
        Console.WriteLine($"📌 Architecture: {RuntimeInformation.ProcessArchitecture}");
        Console.WriteLine($"📌 Processors: {Environment.ProcessorCount}");
        Console.WriteLine($"📌 Date: {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
        Console.WriteLine(new string('─', 70));
        Console.WriteLine();
    }

    private static async Task<BenchmarkResult> RunBenchmarkAsync(string name, Func<long> benchmark)
    {
        Console.Write($"⏱️  Testing {name}... ");
        
        GC.Collect();
        GC.WaitForPendingFinalizers();
        GC.Collect();
        
        var memBefore = GC.GetTotalMemory(true);
        var sw = Stopwatch.StartNew();
        
        var iterations = benchmark();
        
        sw.Stop();
        var memAfter = GC.GetTotalMemory(false);
        
        var result = new BenchmarkResult
        {
            Name = name,
            ElapsedMs = sw.Elapsed.TotalMilliseconds,
            Iterations = iterations,
            MemoryUsedBytes = memAfter - memBefore,
            OperationsPerSecond = iterations / sw.Elapsed.TotalSeconds
        };
        
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"✅ {result.ElapsedMs:F2}ms ({result.OperationsPerSecond:N0} ops/sec)");
        Console.ResetColor();
        
        await Task.Delay(50); // Small delay between tests
        return result;
    }

    // ═══════════════════════════════════════════════════════════════════
    // BENCHMARK TESTS
    // ═══════════════════════════════════════════════════════════════════

    private static long TestFibonacci()
    {
        const int n = 40;
        long result = Fibonacci(n);
        return result;
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static long Fibonacci(int n)
    {
        if (n <= 1) return n;
        return Fibonacci(n - 1) + Fibonacci(n - 2);
    }

    private static long TestFibonacciIterative()
    {
        const int iterations = 1_000_000;
        long sum = 0;
        for (int i = 0; i < iterations; i++)
        {
            sum += FibonacciIterative(50);
        }
        return iterations;
    }

    private static long FibonacciIterative(int n)
    {
        if (n <= 1) return n;
        long a = 0, b = 1;
        for (int i = 2; i <= n; i++)
        {
            long temp = a + b;
            a = b;
            b = temp;
        }
        return b;
    }

    private static long TestJsonSerialization()
    {
        const int iterations = 100_000;
        var data = CreateTestDataList(100);
        
        for (int i = 0; i < iterations; i++)
        {
            _ = JsonSerializer.Serialize(data);
        }
        return iterations;
    }

    private static long TestJsonDeserialization()
    {
        const int iterations = 100_000;
        var data = CreateTestDataList(100);
        var json = JsonSerializer.Serialize(data);
        
        for (int i = 0; i < iterations; i++)
        {
            _ = JsonSerializer.Deserialize<List<TestData>>(json);
        }
        return iterations;
    }

    private static long TestCollectionOperations()
    {
        const int size = 1_000_000;
        var list = new List<int>(size);
        
        // Add
        for (int i = 0; i < size; i++)
            list.Add(i);
        
        // Contains
        for (int i = 0; i < 1000; i++)
            _ = list.Contains(i * 500);
        
        // IndexOf
        for (int i = 0; i < 1000; i++)
            _ = list.IndexOf(i * 500);
        
        // Remove
        for (int i = 0; i < 10000; i++)
            list.Remove(i);
        
        return size + 2000 + 10000;
    }

    private static long TestLinqOperations()
    {
        const int iterations = 1000;
        var data = Enumerable.Range(1, 10000).ToList();
        long count = 0;
        
        for (int i = 0; i < iterations; i++)
        {
            var result = data
                .Where(x => x % 2 == 0)
                .Select(x => x * 2)
                .OrderByDescending(x => x)
                .Take(100)
                .Sum();
            count += result > 0 ? 1 : 0;
        }
        return iterations;
    }

    private static long TestStringOperations()
    {
        const int iterations = 100_000;
        
        for (int i = 0; i < iterations; i++)
        {
            var sb = new StringBuilder();
            for (int j = 0; j < 100; j++)
            {
                sb.Append("Hello");
                sb.Append(j);
            }
            var result = sb.ToString();
            _ = result.ToUpper();
            _ = result.ToLower();
            _ = result.Replace("Hello", "World");
            _ = result.Split('0');
        }
        return iterations;
    }

    private static long TestCryptography()
    {
        const int iterations = 100_000;
        var data = Encoding.UTF8.GetBytes("The quick brown fox jumps over the lazy dog - Performance Test!");
        
        using var sha256 = SHA256.Create();
        for (int i = 0; i < iterations; i++)
        {
            _ = sha256.ComputeHash(data);
        }
        return iterations;
    }

    private static long TestParallelProcessing()
    {
        const int size = 10_000_000;
        var data = Enumerable.Range(1, size).ToArray();
        long sum = 0;
        
        Parallel.ForEach(
            Partitioner.Create(0, data.Length),
            () => 0L,
            (range, state, local) =>
            {
                for (int i = range.Item1; i < range.Item2; i++)
                    local += data[i] * 2;
                return local;
            },
            local => Interlocked.Add(ref sum, local)
        );
        
        return size;
    }

    private static long TestAsyncOperations()
    {
        const int iterations = 10_000;
        var tasks = new Task<int>[iterations];
        
        for (int i = 0; i < iterations; i++)
        {
            int value = i;
            tasks[i] = Task.Run(() => value * 2);
        }
        
        Task.WaitAll(tasks);
        return iterations;
    }

    private static long TestMemoryAllocation()
    {
        const int iterations = 100_000;
        
        for (int i = 0; i < iterations; i++)
        {
            var array = new byte[1024];
            var list = new List<int>(100);
            var dict = new Dictionary<int, string>(10);
            
            for (int j = 0; j < 100; j++)
            {
                list.Add(j);
                dict[j] = j.ToString();
            }
        }
        return iterations;
    }

    private static long TestDictionaryOperations()
    {
        const int size = 100_000;
        var dict = new Dictionary<string, int>(size);
        
        // Insert
        for (int i = 0; i < size; i++)
            dict[$"key_{i}"] = i;
        
        // Lookup
        for (int i = 0; i < size; i++)
            _ = dict[$"key_{i}"];
        
        // TryGetValue
        for (int i = 0; i < size; i++)
            dict.TryGetValue($"key_{i}", out _);
        
        // ContainsKey
        for (int i = 0; i < size; i++)
            _ = dict.ContainsKey($"key_{i}");
        
        return size * 4;
    }

    private static long TestSpanOperations()
    {
        const int iterations = 1_000_000;
        var array = new int[1000];
        
        for (int i = 0; i < iterations; i++)
        {
            var span = array.AsSpan();
            span.Fill(42);
            
            var slice = span.Slice(100, 500);
            var sum = 0;
            foreach (var item in slice)
                sum += item;
            
            span.Clear();
        }
        return iterations;
    }

    private static long TestRegexOperations()
    {
        const int iterations = 50_000;
        var pattern = new System.Text.RegularExpressions.Regex(
            @"\b[A-Za-z0-9._%+-]+@[A-Za-z0-9.-]+\.[A-Z|a-z]{2,}\b",
            System.Text.RegularExpressions.RegexOptions.Compiled);
        
        var testString = "Contact us at test@example.com or support@company.org for more info.";
        
        for (int i = 0; i < iterations; i++)
        {
            _ = pattern.Matches(testString);
            _ = pattern.IsMatch(testString);
            _ = pattern.Replace(testString, "[EMAIL]");
        }
        return iterations * 3;
    }

    private static long TestSorting()
    {
        const int iterations = 1000;
        var random = new Random(42);
        
        for (int i = 0; i < iterations; i++)
        {
            var array = new int[10000];
            for (int j = 0; j < array.Length; j++)
                array[j] = random.Next();
            
            Array.Sort(array);
        }
        return iterations;
    }

    // ═══════════════════════════════════════════════════════════════════
    // HELPER METHODS
    // ═══════════════════════════════════════════════════════════════════

    private static List<TestData> CreateTestDataList(int count)
    {
        var list = new List<TestData>(count);
        for (int i = 0; i < count; i++)
        {
            list.Add(new TestData
            {
                Id = i,
                Name = $"Item_{i}",
                Value = i * 1.5,
                IsActive = i % 2 == 0,
                Tags = new[] { "tag1", "tag2", "tag3" },
                Metadata = new Dictionary<string, object>
                {
                    ["key1"] = i,
                    ["key2"] = $"value_{i}"
                }
            });
        }
        return list;
    }

    private static void PrintSummary(BenchmarkResults results)
    {
        Console.WriteLine();
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("╔══════════════════════════════════════════════════════════════════╗");
        Console.WriteLine("║                    📊 BENCHMARK SUMMARY                          ║");
        Console.WriteLine("╚══════════════════════════════════════════════════════════════════╝");
        Console.ResetColor();
        Console.WriteLine();
        
        Console.WriteLine($"🏷️  .NET Version: {results.DotNetVersion}");
        Console.WriteLine($"💾 Total Memory Used: {results.TotalMemoryBytes / 1024.0 / 1024.0:F2} MB");
        Console.WriteLine($"🗑️  GC Collections: Gen0={results.Gen0Collections}, Gen1={results.Gen1Collections}, Gen2={results.Gen2Collections}");
        Console.WriteLine();
        
        var totalTime = 
            results.FibonacciResult.ElapsedMs +
            results.FibonacciIterativeResult.ElapsedMs +
            results.JsonSerializationResult.ElapsedMs +
            results.JsonDeserializationResult.ElapsedMs +
            results.CollectionOperationsResult.ElapsedMs +
            results.LinqOperationsResult.ElapsedMs +
            results.StringOperationsResult.ElapsedMs +
            results.CryptographyResult.ElapsedMs +
            results.ParallelProcessingResult.ElapsedMs +
            results.AsyncOperationsResult.ElapsedMs +
            results.MemoryAllocationResult.ElapsedMs +
            results.DictionaryOperationsResult.ElapsedMs +
            results.SpanOperationsResult.ElapsedMs +
            results.RegexOperationsResult.ElapsedMs +
            results.SortingResult.ElapsedMs;
        
        Console.WriteLine($"⏱️  Total Execution Time: {totalTime:F2} ms ({totalTime/1000.0:F2} sec)");
        Console.WriteLine();
        
        Console.WriteLine("📈 Individual Test Results:");
        Console.WriteLine(new string('─', 70));
        PrintResultLine("Fibonacci (Recursive)", results.FibonacciResult);
        PrintResultLine("Fibonacci (Iterative)", results.FibonacciIterativeResult);
        PrintResultLine("JSON Serialization", results.JsonSerializationResult);
        PrintResultLine("JSON Deserialization", results.JsonDeserializationResult);
        PrintResultLine("Collection Operations", results.CollectionOperationsResult);
        PrintResultLine("LINQ Operations", results.LinqOperationsResult);
        PrintResultLine("String Operations", results.StringOperationsResult);
        PrintResultLine("Cryptography (SHA256)", results.CryptographyResult);
        PrintResultLine("Parallel Processing", results.ParallelProcessingResult);
        PrintResultLine("Async Operations", results.AsyncOperationsResult);
        PrintResultLine("Memory Allocation", results.MemoryAllocationResult);
        PrintResultLine("Dictionary Operations", results.DictionaryOperationsResult);
        PrintResultLine("Span<T> Operations", results.SpanOperationsResult);
        PrintResultLine("Regex Operations", results.RegexOperationsResult);
        PrintResultLine("Sorting Algorithms", results.SortingResult);
        Console.WriteLine(new string('─', 70));
    }

    private static void PrintResultLine(string name, BenchmarkResult result)
    {
        var nameFormatted = name.PadRight(25);
        Console.WriteLine($"  {nameFormatted} │ {result.ElapsedMs,10:F2} ms │ {result.OperationsPerSecond,15:N0} ops/sec");
    }

    private static async Task SaveResultsAsync(BenchmarkResults results)
    {
        var json = JsonSerializer.Serialize(results, new JsonSerializerOptions { WriteIndented = true });
        var fileName = $"benchmark_results_{results.DotNetVersion.Replace(" ", "_").Replace(".", "_")}_{DateTime.Now:yyyyMMdd_HHmmss}.json";
        var path = Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "..", "BenchmarkResults", fileName);
        
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(path)!);
            await File.WriteAllTextAsync(path, json);
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine($"💾 Results saved to: {Path.GetFullPath(path)}");
            Console.ResetColor();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"⚠️  Could not save results: {ex.Message}");
        }
    }
}

// ═══════════════════════════════════════════════════════════════════
// DATA MODELS
// ═══════════════════════════════════════════════════════════════════

public class TestData
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public double Value { get; set; }
    public bool IsActive { get; set; }
    public string[] Tags { get; set; } = Array.Empty<string>();
    public Dictionary<string, object> Metadata { get; set; } = new();
}

public class BenchmarkResult
{
    public string Name { get; set; } = string.Empty;
    public double ElapsedMs { get; set; }
    public long Iterations { get; set; }
    public long MemoryUsedBytes { get; set; }
    public double OperationsPerSecond { get; set; }
}

public class BenchmarkResults
{
    public string DotNetVersion { get; set; } = string.Empty;
    public DateTime Timestamp { get; set; } = DateTime.Now;
    public long TotalMemoryBytes { get; set; }
    public int Gen0Collections { get; set; }
    public int Gen1Collections { get; set; }
    public int Gen2Collections { get; set; }
    
    public BenchmarkResult FibonacciResult { get; set; } = new();
    public BenchmarkResult FibonacciIterativeResult { get; set; } = new();
    public BenchmarkResult JsonSerializationResult { get; set; } = new();
    public BenchmarkResult JsonDeserializationResult { get; set; } = new();
    public BenchmarkResult CollectionOperationsResult { get; set; } = new();
    public BenchmarkResult LinqOperationsResult { get; set; } = new();
    public BenchmarkResult StringOperationsResult { get; set; } = new();
    public BenchmarkResult CryptographyResult { get; set; } = new();
    public BenchmarkResult ParallelProcessingResult { get; set; } = new();
    public BenchmarkResult AsyncOperationsResult { get; set; } = new();
    public BenchmarkResult MemoryAllocationResult { get; set; } = new();
    public BenchmarkResult DictionaryOperationsResult { get; set; } = new();
    public BenchmarkResult SpanOperationsResult { get; set; } = new();
    public BenchmarkResult RegexOperationsResult { get; set; } = new();
    public BenchmarkResult SortingResult { get; set; } = new();
}
