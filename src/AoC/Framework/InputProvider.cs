namespace AoC.Framework;

/// <summary>One example from an example file, with the answer the puzzle gives for it (if written down).</summary>
public sealed record ExampleCase(int Number, Input Input, string? Expected);

/// <summary>
/// Reads the inputs you paste into <c>Inputs/</c>:
/// <list type="bullet">
///   <item><c>dayNN.txt</c>: your real puzzle input</item>
///   <item><c>dayNN.example.txt</c>: the example(s) from the puzzle text (used with <c>-e</c>)</item>
///   <item><c>dayNN.example2.txt</c>: optional, different example(s) for part 2</item>
/// </list>
/// An example file can hold several examples, each ended by a <c>--- answer</c> line:
/// <code>
/// roygbv
/// --- 11
/// vbgyor
/// --- 30
/// </code>
/// <c>--- 11 | 42</c> gives part 1's and part 2's answers for the same example.
/// </summary>
public static partial class InputProvider
{
    /// <summary>The file a part reads from. Part 2's example falls back to the part 1 example.</summary>
    public static string PathFor(int day, int part, bool example)
    {
        if (!example) return Paths.InputFile(day);
        if (part == 2 && HasContent(Paths.Example2File(day))) return Paths.Example2File(day);
        return Paths.ExampleFile(day);
    }

    /// <summary>
    /// Loads the real input, or with <paramref name="example"/> one example: number
    /// <paramref name="exampleNumber"/>, or the first one when it's null.
    /// </summary>
    public static bool TryLoad(int day, int part, bool example, out Input input, out string problem, int? exampleNumber = null)
    {
        input = new Input("");
        if (!example)
        {
            if (!TryRead(day, part, false, out var text, out problem)) return false;
            input = new Input(text);
            return true;
        }

        if (!TryLoadExamples(day, part, out var cases, out problem, exampleNumber ?? 1)) return false;
        input = cases[0].Input;
        return true;
    }

    /// <summary>
    /// Loads every example in the part's example file, with expected answers for that part.
    /// With <paramref name="only"/>, keeps just that example (numbered from 1).
    /// </summary>
    public static bool TryLoadExamples(int day, int part, out List<ExampleCase> cases, out string problem, int? only = null)
    {
        cases = [];
        if (!TryRead(day, part, true, out var text, out problem)) return false;

        var path = PathFor(day, part, true);
        var filePart = path == Paths.Example2File(day) ? 2 : 1;
        cases = ParseExamples(text, part, filePart);
        if (cases.Count == 0)
        {
            problem = $"[yellow]{Paths.Pretty(path)}[/] only has [blue]---[/] lines. Paste the example input above them.";
            return false;
        }

        if (only is null) return true;
        if (only >= 1 && only <= cases.Count)
        {
            cases = [cases[only.Value - 1]];
            return true;
        }

        problem = cases.Count == 1
            ? $"There's no example {only}: [yellow]{Paths.Pretty(path)}[/] has only 1 example."
            : $"There's no example {only}: [yellow]{Paths.Pretty(path)}[/] has examples 1 to {cases.Count}.";
        cases = [];
        return false;
    }

    /// <summary>
    /// Splits an example file on <c>---</c> lines. A single answer after <c>---</c> belongs to the
    /// file's own part (part 1 for example.txt, part 2 for example2.txt); <c>a | b</c> gives both.
    /// </summary>
    internal static List<ExampleCase> ParseExamples(string text, int part, int filePart)
    {
        var lines = text.Replace("\r\n", "\n").Replace('\r', '\n').Split('\n');
        var cases = new List<ExampleCase>();
        var current = new List<string>();

        foreach (var line in lines)
        {
            var match = Separator().Match(line);
            // "--- scanner 0 ---" style lines are puzzle input, not separators.
            if (match.Success && !match.Groups[1].Value.Contains("---"))
            {
                Add(match.Groups[1].Value);
                current.Clear();
            }
            else
            {
                current.Add(line);
            }
        }
        Add(null);
        return cases;

        void Add(string? answers)
        {
            var start = current.FindIndex(l => l.Length > 0);
            if (start < 0) return;   // nothing but blank lines
            var end = current.FindLastIndex(l => l.Length > 0);
            var body = string.Join('\n', current.Skip(start).Take(end - start + 1));
            cases.Add(new ExampleCase(cases.Count + 1, new Input(body), ExpectedFor(answers, part, filePart)));
        }
    }

    private static string? ExpectedFor(string? answers, int part, int filePart)
    {
        if (string.IsNullOrWhiteSpace(answers)) return null;

        if (answers.Contains('|'))
        {
            var values = answers.Split('|');
            var value = part <= values.Length ? values[part - 1].Trim() : "";
            return value.Length > 0 ? value : null;
        }

        return part == filePart ? answers.Trim() : null;
    }

    private static bool TryRead(int day, int part, bool example, out string text, out string problem)
    {
        var path = PathFor(day, part, example);
        text = "";
        problem = "";

        if (HasContent(path))
        {
            text = File.ReadAllText(path);
            return true;
        }

        if (example)
        {
            // Create the empty example file so it's ready to paste into.
            if (!File.Exists(path))
            {
                Directory.CreateDirectory(Paths.InputsDir);
                File.WriteAllText(path, "");
            }
            problem = $"No example for day {day} yet. Paste the example from the puzzle into [yellow]{Paths.Pretty(path)}[/].";
            return false;
        }

        problem = File.Exists(path)
            ? $"The input for day {day} is empty. Paste your input into [yellow]{Paths.Pretty(path)}[/]."
            : $"No input for day {day}. Create [yellow]{Paths.Pretty(path)}[/] and paste your input into it.";

        if (HasContent(Paths.ExampleFile(day)))
            problem += $"\n  To run on the example instead, add [blue]-e[/]: [blue]aoc {day} {part} -e[/]";

        return false;
    }

    private static bool HasContent(string path) =>
        File.Exists(path) && !string.IsNullOrWhiteSpace(File.ReadAllText(path));

    // "---" alone, or "--- <answer>". "----" (more dashes) is not a separator.
    [GeneratedRegex(@"^---(?:\s+(.*?))?\s*$")]
    private static partial Regex Separator();
}
