namespace AoC.Framework;

/// <summary>Locations in the source tree (not bin/), so inputs and scaffolded files land next to your code.</summary>
public static class Paths
{
    public const int Year = 2026;

    public static string ProjectDir { get; } = FindProjectDir();
    public static string InputsDir => Path.Combine(ProjectDir, "Inputs");
    public static string DaysDir => Path.Combine(ProjectDir, "Days");

    public static string DayDir(int day) => Path.Combine(DaysDir, $"Day{day:00}");
    public static string InputFile(int day) => Path.Combine(InputsDir, $"day{day:00}.txt");
    public static string ExampleFile(int day) => Path.Combine(InputsDir, $"day{day:00}.example.txt");
    public static string Example2File(int day) => Path.Combine(InputsDir, $"day{day:00}.example2.txt");

    /// <summary>A path relative to the current directory, for shorter messages.</summary>
    public static string Pretty(string path) => Path.GetRelativePath(Environment.CurrentDirectory, path);

    /// <summary>Today's puzzle day during December of <see cref="Year"/>, otherwise null.</summary>
    public static int? Today
    {
        get
        {
            var now = DateTime.Now;
            return now is { Year: Year, Month: 12, Day: <= 25 } ? now.Day : null;
        }
    }

    private static string FindProjectDir()
    {
        foreach (var start in new[] { AppContext.BaseDirectory, Environment.CurrentDirectory })
        {
            for (var dir = new DirectoryInfo(start); dir is not null; dir = dir.Parent)
            {
                if (File.Exists(Path.Combine(dir.FullName, "AoC.csproj")))
                    return dir.FullName;

                var nested = Path.Combine(dir.FullName, "src", "AoC");
                if (File.Exists(Path.Combine(nested, "AoC.csproj")))
                    return nested;
            }
        }

        return Environment.CurrentDirectory;
    }
}
