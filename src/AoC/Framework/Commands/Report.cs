using Spectre.Console;

namespace AoC.Framework.Commands;

/// <summary>One solution run on one example.</summary>
internal sealed record ExampleResult(RunResult Run, ExampleCase Case)
{
    /// <summary>True/false when an expected answer was given and the solution answered; otherwise null.</summary>
    public bool? Correct => Case.Expected is null || Run.Status != RunStatus.Solved
        ? null
        : Run.Answer == Case.Expected;
}

/// <summary>Renders run and benchmark results as Spectre tables.</summary>
internal static class Report
{
    private const string ExampleTitle = "[black on yellow] EXAMPLE INPUT [/]";

    public static void Examples(IReadOnlyList<ExampleResult> results)
    {
        var showVersions = results.Any(r => !r.Run.Info.IsOriginal) ||
                           results.Select(r => r.Run.Info).Distinct().GroupBy(i => i.Part).Any(g => g.Count() > 1);
        var showNumbers = results.Any(r => r.Case.Number > 1);
        var checking = results.Any(r => r.Case.Expected is not null);

        var table = new Table().RoundedBorder().BorderColor(Color.Yellow).Title(ExampleTitle);
        table.AddColumn("[bold]Part[/]", c => c.Centered());
        if (showVersions) table.AddColumn("[bold]Version[/]", c => c.NoWrap());
        if (showNumbers) table.AddColumn("[bold]#[/]", c => c.RightAligned());
        table.AddColumn("[bold]Input[/]");
        if (checking) table.AddColumn("[bold]Expected[/]");
        table.AddColumn("[bold]Answer[/]");
        table.AddColumn("[bold]Time[/]", c => c.RightAligned().NoWrap());
        if (checking) table.AddColumn("", c => c.Centered());

        foreach (var r in results)
        {
            var row = new List<string> { $"{r.Run.Info.Part}" };
            if (showVersions) row.Add(Markup.Escape(r.Run.Info.VersionLabel));
            if (showNumbers) row.Add($"{r.Case.Number}");
            row.Add(InputPreview(r.Case.Input));
            if (checking) row.Add(r.Case.Expected is null ? "[grey]-[/]" : Markup.Escape(r.Case.Expected));
            row.Add(r.Correct == false
                ? $"[red]{Markup.Escape(r.Run.Answer!)}[/]"
                : AnswerCell(r.Run.Status, r.Run.Answer, null));
            row.Add(r.Run.Status == RunStatus.Solved ? Format.Time(r.Run.Elapsed) : "[grey]-[/]");
            if (checking) row.Add(r.Correct switch { true => "[green]✓[/]", false => "[red]✗[/]", _ => "" });
            table.AddRow(row.ToArray());
        }

        AnsiConsole.Write(table);

        // Examples with an expected answer count as failed when the answer is wrong or the solution threw.
        // Unfinished parts (NotImplementedException) aren't counted.
        var checkedResults = results
            .Where(r => r.Case.Expected is not null && r.Run.Status != RunStatus.NotImplemented)
            .ToList();
        if (checkedResults.Count > 0)
        {
            var failed = checkedResults.Count(r => r.Correct != true);
            AnsiConsole.MarkupLine((failed, checkedResults.Count) switch
            {
                (0, 1) => "[green]✓ The example is correct.[/]",
                (_, 1) => "[red]✗ The example failed.[/]",
                (0, var n) => $"[green]✓ All {n} checked examples are correct.[/]",
                var (f, n) => $"[red]✗ {f} of {n} checked examples failed.[/]",
            });
        }

        foreach (var r in results.Where(r => r.Run.Error is not null))
        {
            var info = r.Run.Info;
            AnsiConsole.WriteLine();
            AnsiConsole.Write(new Rule(
                $"[red]Day {info.Day} part {info.Part} ({Markup.Escape(info.VersionLabel)}) threw on example {r.Case.Number}[/]").LeftJustified());
            AnsiConsole.WriteException(r.Run.Error!, ExceptionFormats.ShortenPaths | ExceptionFormats.ShortenTypes);
        }
    }

    /// <summary>The first line of an example, shortened, plus how many more lines it has.</summary>
    private static string InputPreview(Input input)
    {
        const int max = 24;
        var lines = input.Lines;
        var first = lines.Length == 0 ? "" : lines[0];
        var text = Markup.Escape(first.Length > max ? first[..(max - 1)] + "…" : first);
        var more = lines.Length - 1;
        return more > 0 ? $"{text} [grey](+{more} line{(more == 1 ? "" : "s")})[/]" : text;
    }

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

    public static void Benchmarks(IReadOnlyList<BenchResult> results, bool example = false)
    {
        var days = string.Join(", ", results.Select(r => r.Info.Day).Distinct());
        var title = $"[bold]Benchmark · day {days}[/]" + (example ? " " + ExampleTitle : "");
        var table = new Table().RoundedBorder().BorderColor(example ? Color.Yellow : Color.Grey).Title(title);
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

        // Windows' clock ticks every 100 ns, so sub-microsecond times can't be compared meaningfully.
        if (time.TotalMicroseconds < 1 || baseTime.Value.TotalMicroseconds < 1) return "[grey]too fast to tell[/]";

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
