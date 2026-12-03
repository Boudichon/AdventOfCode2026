namespace AoC.Framework;

/// <summary>Reads the puzzle input you pasted into <c>Inputs/dayNN.txt</c>.</summary>
public static class InputProvider
{
    public static bool TryLoad(int day, out Input input, out string problem)
    {
        var path = Paths.InputFile(day);
        input = new Input("");

        if (!File.Exists(path))
        {
            problem = $"No input for day {day}. Create [yellow]{Paths.Pretty(path)}[/] and paste your input into it.";
            return false;
        }

        input = new Input(File.ReadAllText(path));
        if (input.Text.Length == 0)
        {
            problem = $"The input for day {day} is empty. Paste your input into [yellow]{Paths.Pretty(path)}[/].";
            return false;
        }

        problem = "";
        return true;
    }
}
