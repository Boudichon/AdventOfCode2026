using Spectre.Console;

namespace AoC.Framework.Commands;

/// <summary>The operations shared by the CLI commands and the interactive menu.</summary>
internal static class Actions
{
    /// <summary>
    /// Runs a day. <paramref name="part"/> null = both parts. <paramref name="version"/> null = latest
    /// version (or every version when <paramref name="all"/> is set). <paramref name="example"/> uses
    /// the example input files instead of the real input: every example, or only number
    /// <paramref name="exampleNumber"/>.
    /// </summary>
    public static int Run(int day, int? part, string? version, bool all, bool example = false, int? exampleNumber = null)
    {
        if (!TrySelect(day, part, version, all, out var selected)) return 1;
        if (example) return RunExamples(day, selected, exampleNumber);
        if (!TryLoadInputs(day, selected, false, out var inputs)) return 1;

        // No spinner here: it redraws its line and would garble anything the solution prints.
        // A header per part shows progress and groups the solution's own output under it.
        var results = new List<RunResult>();
        foreach (var s in selected)
        {
            AnsiConsole.MarkupLine($"[grey]▸ Day {s.Day} part {s.Part} ({Markup.Escape(s.VersionLabel)})[/]");
            results.Add(Runner.Run(s, inputs[s.Part]));
        }

        AnsiConsole.WriteLine();
        Report.Runs(results);
        return results.Any(r => r.Status == RunStatus.Failed) ? 1 : 0;
    }

    /// <summary>Runs each selected solution on every example in its example file and checks expected answers.</summary>
    private static int RunExamples(int day, List<SolutionInfo> selected, int? only)
    {
        var examplesByPart = new Dictionary<int, List<ExampleCase>>();
        var problems = new List<string>();
        foreach (var p in selected.Select(s => s.Part).Distinct())
        {
            if (InputProvider.TryLoadExamples(day, p, out var cases, out var problem, only))
                examplesByPart[p] = cases;
            else if (!problems.Contains(problem))
                problems.Add(problem);
        }

        if (problems.Count > 0)
        {
            foreach (var problem in problems) AnsiConsole.MarkupLine($"[red]✗[/] {problem}");
            return 1;
        }

        var results = new List<ExampleResult>();
        foreach (var s in selected)
        {
            var cases = examplesByPart[s.Part];
            var file = Markup.Escape(Path.GetFileName(InputProvider.PathFor(day, s.Part, true)));
            foreach (var c in cases)
            {
                var which = only is not null ? $"example {c.Number}"
                    : cases.Count > 1 ? $"example {c.Number}/{cases.Count}"
                    : "example";
                AnsiConsole.MarkupLine(
                    $"[grey]▸ Day {s.Day} part {s.Part} ({Markup.Escape(s.VersionLabel)})[/] [yellow]· {which}[/] [grey]({file})[/]");
                results.Add(new ExampleResult(Runner.Run(s, c.Input), c));
            }
        }

        AnsiConsole.WriteLine();
        Report.Examples(results);
        return results.Any(r => r.Run.Status == RunStatus.Failed || r.Correct == false) ? 1 : 0;
    }

    /// <summary>Benchmarks every version of the part(s), unless one version is named.</summary>
    public static int Bench(int day, int? part, string? version, int? iterations, bool example = false, int? exampleNumber = null)
    {
        if (!TrySelect(day, part, version, all: version is null, out var selected)) return 1;
        if (!TryLoadInputs(day, selected, example, out var inputs, exampleNumber)) return 1;

        if (Benchmarker.IsDebugBuild)
            AnsiConsole.MarkupLine("[yellow]⚠ Debug build: timings are not representative. Use the launcher script or `-c Release`.[/]");

        var results = new List<BenchResult>();
        AnsiConsole.Status().Spinner(Spinner.Known.Clock).Start("Benchmarking...", ctx =>
        {
            foreach (var s in selected)
            {
                ctx.Status($"Benchmarking day {s.Day} part {s.Part} ([yellow]{Markup.Escape(s.VersionLabel)}[/])...");
                results.Add(Benchmarker.Bench(s, inputs[s.Part], iterations));
            }
        });

        Report.Benchmarks(results, example);
        return 0;
    }

    public static int NewDay(int day)
    {
        if (!ValidDay(day)) return 1;
        try
        {
            var created = Scaffolder.NewDay(day);
            AnsiConsole.MarkupLine($"[green]✓ Created day {day}:[/]");
            foreach (var f in created)
                AnsiConsole.MarkupLine($"  [grey]•[/] {Markup.Escape(Paths.Pretty(f))}");
            AnsiConsole.MarkupLine($"Paste the puzzle's example into [yellow]{Markup.Escape(Paths.Pretty(Paths.ExampleFile(day)))}[/] and try it with [blue]aoc {day} 1 -e[/].");
            AnsiConsole.MarkupLine($"Paste your real input into [yellow]{Markup.Escape(Paths.Pretty(Paths.InputFile(day)))}[/] and run [blue]aoc {day} 1[/].");
            return 0;
        }
        catch (InvalidOperationException ex)
        {
            AnsiConsole.MarkupLine($"[red]{Markup.Escape(ex.Message)}[/]");
            return 1;
        }
    }

    public static int NewVersion(int day, int part, string? label)
    {
        try
        {
            var path = Scaffolder.NewVersion(day, part, label);
            var className = Path.GetFileNameWithoutExtension(path);
            AnsiConsole.MarkupLine($"[green]✓ Created {Markup.Escape(Paths.Pretty(path))}[/] (a copy of the latest version; the original is untouched).");
            AnsiConsole.MarkupLine($"Edit it, then compare with [blue]aoc {day} {part} --all[/] or [blue]aoc bench {day} {part}[/].");
            AnsiConsole.MarkupLine($"[grey]Not worth it? Just delete {Markup.Escape(className)}.cs.[/]");
            return 0;
        }
        catch (InvalidOperationException ex)
        {
            AnsiConsole.MarkupLine($"[red]{Markup.Escape(ex.Message)}[/]");
            return 1;
        }
    }

    public static bool ValidDay(int day)
    {
        if (day is >= 1 and <= 25) return true;
        AnsiConsole.MarkupLine($"[red]Day must be between 1 and 25 (got {day}).[/]");
        return false;
    }

    private static bool TrySelect(int day, int? part, string? version, bool all, out List<SolutionInfo> selected)
    {
        selected = [];
        if (!ValidDay(day)) return false;

        if (part is not null and not (1 or 2))
        {
            AnsiConsole.MarkupLine($"[red]Part must be 1 or 2 (got {part}).[/]");
            return false;
        }

        if (!Registry.Days.Contains(day))
        {
            AnsiConsole.MarkupLine($"[red]Day {day} has no solutions yet.[/] Create it with [blue]aoc new {day}[/].");
            return false;
        }

        if (version is not null)
        {
            if (part is null)
            {
                AnsiConsole.MarkupLine("[red]Specify a part when choosing a version, e.g. [blue]aoc 3 2 --version v2[/].[/]");
                return false;
            }

            var found = Registry.Find(day, part.Value, version);
            if (found is null)
            {
                var available = string.Join(", ", Registry.Versions(day, part.Value).Select(v => v.VersionLabel));
                AnsiConsole.MarkupLine($"[red]Day {day} part {part} has no version '{Markup.Escape(version)}'.[/] Available: {Markup.Escape(available)}");
                return false;
            }

            selected.Add(found);
            return true;
        }

        foreach (var p in part is null ? [1, 2] : new[] { part.Value })
        {
            if (all) selected.AddRange(Registry.Versions(day, p));
            else if (Registry.Latest(day, p) is { } latest) selected.Add(latest);
        }

        if (selected.Count == 0)
        {
            AnsiConsole.MarkupLine($"[red]Day {day} part {part} has no solution yet.[/]");
            return false;
        }

        return true;
    }

    /// <summary>Loads the input for each part being run (parts can have different example files).</summary>
    private static bool TryLoadInputs(int day, List<SolutionInfo> selected, bool example, out Dictionary<int, Input> inputs, int? exampleNumber = null)
    {
        inputs = [];
        var problems = new List<string>();

        foreach (var part in selected.Select(s => s.Part).Distinct())
        {
            if (InputProvider.TryLoad(day, part, example, out var input, out var problem, exampleNumber))
                inputs[part] = input;
            else if (!problems.Contains(problem))
                problems.Add(problem);
        }

        foreach (var problem in problems)
            AnsiConsole.MarkupLine($"[red]✗[/] {problem}");
        return problems.Count == 0;
    }
}
