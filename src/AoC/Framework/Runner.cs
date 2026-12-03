using System.Diagnostics;
using System.Reflection;

namespace AoC.Framework;

public enum RunStatus { Solved, NotImplemented, Failed }

public sealed record RunResult(SolutionInfo Info, RunStatus Status, string? Answer, TimeSpan Elapsed, Exception? Error);

public static class Runner
{
    /// <summary>
    /// Runs one solution. Each run gets a fresh <see cref="Input"/> so cached parsing
    /// (Lines, Blocks...) from one version never makes another version look faster.
    /// </summary>
    public static RunResult Run(SolutionInfo info, Input input)
    {
        var fresh = new Input(input.Text);
        var sw = Stopwatch.StartNew();
        try
        {
            var answer = info.CreateInstance().Solve(fresh);
            sw.Stop();
            return new RunResult(info, RunStatus.Solved, answer?.ToString() ?? "null", sw.Elapsed, null);
        }
        catch (Exception ex)
        {
            sw.Stop();
            var error = Unwrap(ex);
            return error is NotImplementedException
                ? new RunResult(info, RunStatus.NotImplemented, null, sw.Elapsed, null)
                : new RunResult(info, RunStatus.Failed, null, sw.Elapsed, error);
        }
    }

    internal static Exception Unwrap(Exception ex) =>
        ex is TargetInvocationException { InnerException: { } inner } ? inner : ex;
}
