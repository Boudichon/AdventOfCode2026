using System.ComponentModel;
using Spectre.Console;
using Spectre.Console.Cli;

namespace AoC.Framework.Commands;

// ── aoc [day] [part] ─────────────────────────────────────────────────────────

public sealed class RunSettings : CommandSettings
{
    [CommandArgument(0, "[day]")]
    [Description("Day to run. Omit to open the interactive menu.")]
    public int? Day { get; init; }

    [CommandArgument(1, "[part]")]
    [Description("1 or 2. Omit to run both parts.")]
    public int? Part { get; init; }

    [CommandOption("-v|--version <NAME>")]
    [Description("Run a specific version (v2, Fast, original...). Requires a part.")]
    public string? Version { get; init; }

    [CommandOption("-a|--all")]
    [Description("Run every version and compare answers and timings.")]
    public bool All { get; init; }

    [CommandOption("-e|--example [NUMBER]")]
    [Description("Use the example input (dayNN.example.txt) instead of your real input. Add a number to run only that example: -e 2.")]
    public FlagValue<int>? Example { get; init; }
}

public sealed class RunCommand : Command<RunSettings>
{
    /// <summary>The number after -e, or null for plain -e (0 is never a valid example number).</summary>
    internal static int? ExampleNumber(FlagValue<int>? flag) =>
        flag is { IsSet: true, Value: not 0 } ? flag.Value : null;

    public override int Execute(CommandContext context, RunSettings settings, CancellationToken cancellationToken)
    {
        if (settings.Day is null)
        {
            if (!AnsiConsole.Profile.Capabilities.Interactive)
            {
                AnsiConsole.MarkupLine("[red]No day given and the console isn't interactive.[/] Try [blue]aoc --help[/].");
                return 1;
            }
            return Menu.Show();
        }

        return Actions.Run(settings.Day.Value, settings.Part, settings.Version, settings.All,
            settings.Example is { IsSet: true }, ExampleNumber(settings.Example));
    }
}

// ── aoc bench <day> [part] ───────────────────────────────────────────────────

public sealed class BenchSettings : CommandSettings
{
    [CommandArgument(0, "<day>")]
    public int Day { get; init; }

    [CommandArgument(1, "[part]")]
    [Description("1 or 2. Omit to benchmark both parts.")]
    public int? Part { get; init; }

    [CommandOption("-v|--version <NAME>")]
    [Description("Benchmark only this version (default: every version).")]
    public string? Version { get; init; }

    [CommandOption("-n|--iterations <N>")]
    [Description("Number of measured runs (default: as many as fit in ~20 seconds).")]
    public int? Iterations { get; init; }

    [CommandOption("-e|--example [NUMBER]")]
    [Description("Benchmark on the example input instead of your real input (the first example, or -e 2 for example 2).")]
    public FlagValue<int>? Example { get; init; }
}

public sealed class BenchCommand : Command<BenchSettings>
{
    public override int Execute(CommandContext context, BenchSettings settings, CancellationToken cancellationToken) =>
        Actions.Bench(settings.Day, settings.Part, settings.Version, settings.Iterations,
            settings.Example is { IsSet: true }, RunCommand.ExampleNumber(settings.Example));
}

// ── aoc new [day] ────────────────────────────────────────────────────────────

public sealed class NewSettings : CommandSettings
{
    [CommandArgument(0, "[day]")]
    [Description("Day to create (default: today).")]
    public int? Day { get; init; }
}

public sealed class NewCommand : Command<NewSettings>
{
    public override int Execute(CommandContext context, NewSettings settings, CancellationToken cancellationToken)
    {
        var day = settings.Day ?? Paths.Today;
        if (day is null)
        {
            AnsiConsole.MarkupLine("[red]It's not December {0}, so give a day: [blue]aoc new 4[/].[/]", Paths.Year);
            return 1;
        }
        return Actions.NewDay(day.Value);
    }
}

// ── aoc try <day> <part> ─────────────────────────────────────────────────────

public sealed class TrySettings : CommandSettings
{
    [CommandArgument(0, "<day>")]
    public int Day { get; init; }

    [CommandArgument(1, "<part>")]
    public int Part { get; init; }

    [CommandOption("--name <LABEL>")]
    [Description("Version name (default: next vN, e.g. v2). Becomes Part2_<LABEL>.")]
    public string? Name { get; init; }
}

public sealed class TryCommand : Command<TrySettings>
{
    public override int Execute(CommandContext context, TrySettings settings, CancellationToken cancellationToken) =>
        Actions.NewVersion(settings.Day, settings.Part, settings.Name);
}
