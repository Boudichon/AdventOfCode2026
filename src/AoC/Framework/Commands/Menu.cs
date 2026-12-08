using Spectre.Console;

namespace AoC.Framework.Commands;

/// <summary>The interactive menu shown when you run <c>aoc</c> with no arguments.</summary>
internal static class Menu
{
    private const string NewDayChoice = "+ Create a new day";
    private const string ExitChoice = "Exit";
    private const string BackChoice = "← Back";

    public static int Show()
    {
        AnsiConsole.Write(new FigletText($"AoC {Paths.Year}").Color(Color.Green));
        AnsiConsole.MarkupLine("[grey]Changed some code? Exit and run again to rebuild.[/]");
        AnsiConsole.WriteLine();

        while (true)
        {
            var today = Paths.Today;
            var choices = Registry.Days.OrderDescending().Select(DayLabel).ToList();
            choices.Add(NewDayChoice);
            choices.Add(ExitChoice);

            var choice = AnsiConsole.Prompt(new SelectionPrompt<string>()
                .Title("[bold]Pick a day[/]" + (today is null ? "" : $" [grey](today is day {today})[/]"))
                .PageSize(15)
                .AddChoices(choices));

            if (choice == ExitChoice) return 0;

            if (choice == NewDayChoice)
            {
                CreateDay();
                continue;
            }

            DayMenu(DayFromLabel(choice));
        }
    }

    private static void DayMenu(int day)
    {
        while (true)
        {
            var actions = new List<(string Label, Action Run)>
            {
                ("Run both parts", () => Actions.Run(day, null, null, false)),
                ("Run part 1", () => Actions.Run(day, 1, null, false)),
                ("Run part 2", () => Actions.Run(day, 2, null, false)),
                ("Run part 1 on the example", () => RunOnExample(day, 1)),
                ("Run part 2 on the example", () => RunOnExample(day, 2)),
                ("Run a specific version...", () => RunSpecificVersion(day)),
                ("Run all versions (compare answers + timings)", () => Actions.Run(day, null, null, true)),
                ("Benchmark all versions", () => Actions.Bench(day, null, null, null)),
                ("Try again: new version of part 1", () => Actions.NewVersion(day, 1, null)),
                ("Try again: new version of part 2", () => Actions.NewVersion(day, 2, null)),
            };

            var choice = AnsiConsole.Prompt(new SelectionPrompt<string>()
                .Title($"[bold]Day {day}[/] — what now?")
                .PageSize(14)
                .AddChoices(actions.Select(a => a.Label).Append(BackChoice)));

            if (choice == BackChoice) return;

            AnsiConsole.WriteLine();
            actions.First(a => a.Label == choice).Run();
            AnsiConsole.WriteLine();
        }
    }

    /// <summary>Runs a part on its examples; asks which one when the file has several.</summary>
    private static void RunOnExample(int day, int part)
    {
        int? only = null;
        if (InputProvider.TryLoadExamples(day, part, out var cases, out _) && cases.Count > 1)
        {
            const int all = 0;
            only = AnsiConsole.Prompt(new SelectionPrompt<int>()
                .Title("Which example?")
                .PageSize(15)
                .UseConverter(n => n == all
                    ? $"All {cases.Count} examples"
                    : $"Example {n}" + (cases[n - 1].Expected is { } e ? $"  [grey](expected {Markup.Escape(e)})[/]" : ""))
                .AddChoices(Enumerable.Range(0, cases.Count + 1)));
            if (only == all) only = null;
        }

        Actions.Run(day, part, null, false, example: true, exampleNumber: only);
    }

    private static void RunSpecificVersion(int day)
    {
        var options = Registry.All.Where(s => s.Day == day).ToList();
        var picked = AnsiConsole.Prompt(new SelectionPrompt<SolutionInfo>()
            .Title("Which version?")
            .UseConverter(s => $"Part {s.Part} · {Markup.Escape(s.VersionLabel)}  [grey]({s.ClassName})[/]")
            .AddChoices(options));
        Actions.Run(day, picked.Part, picked.IsOriginal ? "original" : picked.Version, false);
    }

    private static void CreateDay()
    {
        var suggested = Paths.Today is { } t && !Registry.Days.Contains(t)
            ? t
            : Registry.Days.DefaultIfEmpty(0).Max() + 1;

        var day = AnsiConsole.Prompt(new TextPrompt<int>("Which day?")
            .DefaultValue(suggested)
            .Validate(d => d is >= 1 and <= 25 ? ValidationResult.Success() : ValidationResult.Error("Day must be 1–25")));

        AnsiConsole.WriteLine();
        if (Actions.NewDay(day) == 0)
            AnsiConsole.MarkupLine("[grey]Exit and run again so the new day gets compiled in.[/]");
        AnsiConsole.WriteLine();
    }

    private static string DayLabel(int day)
    {
        string Count(int part)
        {
            var n = Registry.Versions(day, part).Count;
            return n switch { 0 => "-", 1 => "1 version", _ => $"{n} versions" };
        }

        var todayTag = Paths.Today == day ? "  [yellow]★ today[/]" : "";
        return $"Day {day:00}  [grey]part 1: {Count(1)} · part 2: {Count(2)}[/]{todayTag}";
    }

    private static int DayFromLabel(string label) => int.Parse(label.AsSpan(4, 2));
}
