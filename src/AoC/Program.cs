using AoC.Framework.Commands;
using Spectre.Console.Cli;

var app = new CommandApp<RunCommand>();

app.Configure(config =>
{
    config.SetApplicationName("aoc");

    config.AddExample("");
    config.AddExample("3");
    config.AddExample("3", "2");
    config.AddExample("3", "2", "-e");
    config.AddExample("3", "2", "-e", "2");
    config.AddExample("3", "2", "--all");
    config.AddExample("3", "2", "--version", "v2");

    config.AddCommand<BenchCommand>("bench")
        .WithDescription("Benchmark every version of a day's solutions.")
        .WithExample("bench", "3")
        .WithExample("bench", "3", "2", "-n", "100");

    config.AddCommand<NewCommand>("new")
        .WithDescription("Create a new day from the templates, with an empty input file.")
        .WithExample("new", "4");

    config.AddCommand<TryCommand>("try")
        .WithDescription("Copy the latest version of a part into a new version to optimize it.")
        .WithExample("try", "3", "2")
        .WithExample("try", "3", "2", "--name", "Fast");
});

return app.Run(args);
