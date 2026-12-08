using System.Diagnostics;

namespace AoC.Framework;

public sealed record BenchResult(
    SolutionInfo Info,
    RunStatus Status,
    string? Answer,
    int Iterations,
    TimeSpan Mean,
    TimeSpan Median,
    TimeSpan Min,
    long AllocatedPerRun,
    Exception? Error);

/// <summary>
/// A lightweight benchmark: warm up, pick an iteration count that fits a time budget,
/// then measure each run. Good for comparing your own versions against each other.
/// </summary>
public static class Benchmarker
{
#if DEBUG
    public static bool IsDebugBuild => true;
#else
    public static bool IsDebugBuild => false;
#endif

    public static readonly TimeSpan DefaultBudget = TimeSpan.FromSeconds(20);

    public static BenchResult Bench(SolutionInfo info, Input input, int? iterations = null, TimeSpan? budget = null)
    {
        // Discard anything the solution prints (Console.WriteLine, Dump...): it would repeat for
        // every run, and console output is slow enough to distort the timings.
        var original = Console.Out;
        Console.SetOut(TextWriter.Null);
        try
        {
            return BenchSilently(info, input, iterations, budget);
        }
        finally
        {
            Console.SetOut(original);
        }
    }

    private static BenchResult BenchSilently(SolutionInfo info, Input input, int? iterations, TimeSpan? budget)
    {
        // Warmup: lets the JIT optimize (tiered compilation) and catches errors early.
        var warmupClock = Stopwatch.StartNew();
        RunResult warm;
        var warmups = 0;
        do
        {
            warm = Runner.Run(info, input);
            warmups++;
            if (warm.Status != RunStatus.Solved)
                return new BenchResult(info, warm.Status, null, 0, default, default, default, 0, warm.Error);
        } while (warmups < 3 && warmupClock.Elapsed < TimeSpan.FromMilliseconds(500));

        var target = budget ?? DefaultBudget;
        var count = iterations ?? (int)Math.Clamp(target.Ticks / Math.Max(1, warm.Elapsed.Ticks), 5, 100_000);

        GC.Collect();
        GC.WaitForPendingFinalizers();
        GC.Collect();

        var times = new TimeSpan[count];
        var allocatedBefore = GC.GetTotalAllocatedBytes(precise: true);
        for (var i = 0; i < count; i++)
        {
            var fresh = new Input(input.Text);
            var solution = info.CreateInstance();
            var sw = Stopwatch.StartNew();
            solution.Solve(fresh);
            sw.Stop();
            times[i] = sw.Elapsed;
        }
        var allocated = GC.GetTotalAllocatedBytes(precise: true) - allocatedBefore;

        Array.Sort(times);
        var mean = TimeSpan.FromTicks((long)times.Average(t => t.Ticks));
        var median = times[count / 2];

        return new BenchResult(info, RunStatus.Solved, warm.Answer, count, mean, median, times[0], allocated / count, null);
    }
}
