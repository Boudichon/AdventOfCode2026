namespace AoC.Framework;

/// <summary>Creates new day folders and new solution versions from templates.</summary>
public static partial class Scaffolder
{
    /// <summary>Creates Days/DayNN/Part1.cs, Part2.cs and an empty Inputs/dayNN.txt. Never overwrites.</summary>
    public static List<string> NewDay(int day)
    {
        var dir = Paths.DayDir(day);
        var created = new List<string>();

        if (Directory.Exists(dir) && Directory.EnumerateFiles(dir, "*.cs").Any())
            throw new InvalidOperationException($"Day {day} already exists in {Paths.Pretty(dir)}.");

        Directory.CreateDirectory(dir);
        Directory.CreateDirectory(Paths.InputsDir);

        WriteNew(Path.Combine(dir, "Part1.cs"), Part1Template(day), created);
        WriteNew(Path.Combine(dir, "Part2.cs"), Part2Template(day), created);
        WriteNew(Paths.ExampleFile(day), "", created);
        WriteNew(Paths.InputFile(day), "", created);

        return created;
    }

    /// <summary>
    /// Copies the latest version of a part into a new file (Part2_v2.cs, Part2_v3.cs, ...)
    /// with the class renamed. The original file is left untouched.
    /// </summary>
    /// <returns>The path of the new file.</returns>
    public static string NewVersion(int day, int part, string? label = null)
    {
        var latest = Registry.Latest(day, part)
            ?? throw new InvalidOperationException($"Day {day} part {part} has no solution to copy yet.");

        label = string.IsNullOrWhiteSpace(label) ? NextVersionLabel(day, part) : label.Trim();
        if (!ValidLabel().IsMatch(label))
            throw new InvalidOperationException($"'{label}' is not a valid version name. Use letters, digits and underscores.");
        if (Registry.Find(day, part, label) is not null)
            throw new InvalidOperationException($"Day {day} part {part} already has a version '{label}'.");

        var sourcePath = FindSourceFile(latest)
            ?? throw new InvalidOperationException(
                $"Could not find the source file for {latest.ClassName} in {Paths.Pretty(Paths.DayDir(day))}.");

        var newClass = $"Part{part}_{label}";
        var targetPath = Path.Combine(Path.GetDirectoryName(sourcePath)!, $"{newClass}.cs");
        if (File.Exists(targetPath))
            throw new InvalidOperationException($"{Paths.Pretty(targetPath)} already exists.");

        var source = File.ReadAllText(sourcePath);
        var renamed = Regex.Replace(source, $@"\b{Regex.Escape(latest.ClassName)}\b", newClass);
        File.WriteAllText(targetPath, renamed);
        return targetPath;
    }

    private static string NextVersionLabel(int day, int part)
    {
        var highest = Registry.Versions(day, part)
            .Select(v => VersionNumber().Match(v.Version))
            .Where(m => m.Success)
            .Select(m => int.Parse(m.Groups[1].Value))
            .DefaultIfEmpty(1)
            .Max();
        return $"v{highest + 1}";
    }

    private static string? FindSourceFile(SolutionInfo info)
    {
        var dir = Paths.DayDir(info.Day);
        if (!Directory.Exists(dir)) return null;

        var byName = Path.Combine(dir, $"{info.ClassName}.cs");
        if (File.Exists(byName)) return byName;

        var classDecl = new Regex($@"\bclass\s+{Regex.Escape(info.ClassName)}\b");
        return Directory.EnumerateFiles(dir, "*.cs", SearchOption.AllDirectories)
            .FirstOrDefault(f => classDecl.IsMatch(File.ReadAllText(f)));
    }

    private static void WriteNew(string path, string content, List<string> created)
    {
        if (File.Exists(path)) return;
        File.WriteAllText(path, content);
        created.Add(path);
    }

    [GeneratedRegex(@"^v(\d+)$", RegexOptions.IgnoreCase)]
    private static partial Regex VersionNumber();

    [GeneratedRegex(@"^\w+$")]
    private static partial Regex ValidLabel();

    private static string Part1Template(int day) => $$"""
        namespace AoC.Days.Day{{day:00}};

        public class Part1 : Solution
        {
            public override object? Solve(Input input)
            {
                // input.Text, input.Lines, input.Blocks, input.Grid, input.Ints() ...
                throw new NotImplementedException();
            }
        }

        """;

    private static string Part2Template(int day) => $$"""
        namespace AoC.Days.Day{{day:00}};

        // To reuse Part 1's parsing, either:
        //   - derive from it: `public class Part2 : Part1` and make shared methods `protected`, or
        //   - put shared code in a Shared.cs file in this folder (e.g. `static class Shared`).
        public class Part2 : Solution
        {
            public override object? Solve(Input input)
            {
                throw new NotImplementedException();
            }
        }

        """;
}
