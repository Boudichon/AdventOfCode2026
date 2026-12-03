using Spectre.Console;

namespace AoC.Framework.Commands;

/// <summary>Renders run and benchmark results as Spectre tables.</summary>
internal static class Report
{
    public static void Runs(IReadOnlyList<RunResult> results)
    {
        var comparing = results.GroupBy(r => (r.Info.Day, r.Info.Part)).Any(g => g.Count() > 1);
        var showVersions = comparing || results.Any(r => !r.Info.IsOriginal);

        var table = new Table().RoundedBorder().BorderColor(Color.Grey);
        table.AddColumn("[bold]Day[/]", c => c.Centered());
        table.AddColumn("[bold]Part[/]", c => c.Centered());
        if (showVersions) table.AddColumn("[bold]Version[/]");
        table.AddColumn("[bold]Answer[/]");
        table.AddColumn("[bold]Time[/]", c => c.RightAligned());
        if (comparing) table.AddColumn("[bold]vs original[/]", c => c.RightAligned());

        foreach (var r in results)
        {
            var baseline = results.FirstOrDefault(b =>
                b.Info.Day == r.Info.Day && b.Info.Part == r.Info.Part && b.Info.IsOriginal);

            var row = new List<string> { $"{r.Info.Day}", $"{r.Info.Part}" };
            if (showVersions) row.Add(Markup.Escape(r.Info.VersionLabel));
            row.Add(AnswerCell(r.Status, r.Answer, baseline is { Status: RunStatus.Solved } && r != baseline ? baseline.Answer : null));
            row.Add(r.Status == RunStatus.Solved ? Format.Time(r.Elapsed) : "[grey]-[/]");
            if (comparing) row.Add(Ratio(r.Status, r.Elapsed, baseline?.Status, baseline?.Elapsed, r == baseline));
            table.AddRow(row.ToArray());
        }

        AnsiConsole.Write(table);
        Errors(results.Where(r => r.Error is not null).Select(r => (r.Info, r.Error!)));
    }

    public static void Benchmarks(IReadOnlyList<BenchResult> results)
    {
        var days = string.Join(", ", results.Select(r => r.Info.Day).Distinct());
        var table = new Table().RoundedBorder().BorderColor(Color.Grey).Title($"[bold]Benchmark · day {days}[/]");
        table.AddColumn("[bold]Part[/]", c => c.Centered());
        table.AddColumn("[bold]Version[/]", c => c.NoWrap());
        table.AddColumn("[bold]Answer[/]", c => c.NoWrap());
        table.AddColumn("[bold]Runs[/]", c => c.RightAligned().NoWrap());
        table.AddColumn("[bold]Median[/]", c => c.RightAligned().NoWrap());
        table.AddColumn("[bold]Min[/]", c => c.RightAligned().NoWrap());
        table.AddColumn("[bold]Alloc/run[/]", c => c.RightAligned().NoWrap());
        table.AddColumn("[bold]vs original[/]", c => c.RightAligned().NoWrap());

        foreach (var r in results)
        {
            var baseline = results.FirstOrDefault(b =>
                b.Info.Day == r.Info.Day && b.Info.Part == r.Info.Part && b.Info.IsOriginal);
            var solved = r.Status == RunStatus.Solved;
            string Cell(string s) => solved ? s : "[grey]-[/]";

            table.AddRow(
                $"{r.Info.Part}",
                Markup.Escape(r.Info.VersionLabel),
                AnswerCell(r.Status, r.Answer, baseline is { Status: RunStatus.Solved } && r != baseline ? baseline.Answer : null),
                Cell($"{r.Iterations:N0}"),
                Cell($"[bold]{Format.Time(r.Median)}[/]"),
                Cell(Format.Time(r.Min)),
                Cell(Format.Bytes(r.AllocatedPerRun)),
                Ratio(r.Status, r.Median, baseline?.Status, baseline?.Median, r == baseline));
        }

        AnsiConsole.Write(table);
        Errors(results.Where(r => r.Error is not null).Select(r => (r.Info, r.Error!)));
    }

    private static string AnswerCell(RunStatus status, string? answer, string? baselineAnswer) => status switch
    {
        RunStatus.NotImplemented => "[grey italic]not solved yet[/]",
        RunStatus.Failed => "[red]error (see below)[/]",
        _ when baselineAnswer is not null && baselineAnswer != answer =>
            $"[red]{Markup.Escape(answer!)}  ✗ differs from original[/]",
        _ when baselineAnswer is not null => $"[green]{Markup.Escape(answer!)}[/]  [green]✓[/]",
        _ => $"[green]{Markup.Escape(answer!)}[/]",
    };

    private static string Ratio(RunStatus status, TimeSpan time, RunStatus? baseStatus, TimeSpan? baseTime, bool isBaseline)
    {
        if (isBaseline) return "[grey]baseline[/]";
        if (status != RunStatus.Solved || baseStatus != RunStatus.Solved || baseTime is null) return "[grey]-[/]";

        var ratio = baseTime.Value.TotalNanoseconds / Math.Max(1, time.TotalNanoseconds);
        return ratio >= 1
            ? $"[green]{ratio:0.##}× faster[/]"
            : $"[red]{1 / ratio:0.##}× slower[/]";
    }

    private static void Errors(IEnumerable<(SolutionInfo Info, Exception Error)> errors)
    {
        foreach (var (info, error) in errors)
        {
            AnsiConsole.WriteLine();
            AnsiConsole.Write(new Rule($"[red]Day {info.Day} part {info.Part} ({Markup.Escape(info.VersionLabel)}) threw[/]").LeftJustified());
            AnsiConsole.WriteException(error, ExceptionFormats.ShortenPaths | ExceptionFormats.ShortenTypes);
        }
    }
}

internal static class Format
{
    public static string Time(TimeSpan t) => t.TotalNanoseconds switch
    {
        < 1_000 => $"{t.TotalNanoseconds:0} ns",
        < 1_000_000 => $"{t.TotalMicroseconds:0.0} µs",
        < 1_000_000_000 => $"{t.TotalMilliseconds:0.00} ms",
        _ => $"{t.TotalSeconds:0.00} s",
    };

    public static string Bytes(long b) => b switch
    {
        < 1024 => $"{b} B",
        < 1024 * 1024 => $"{b / 1024.0:0.0} KB",
        _ => $"{b / (1024.0 * 1024):0.0} MB",
    };
}
