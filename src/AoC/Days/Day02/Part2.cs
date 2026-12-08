// Strategy: Group identical colors together. 
// Repeatedly pick the unused color that is farthest ahead on the wheel.
// Add the jump to reach it from the previous color, 
// then add a full lap for each extra copy of that color.
//
// Utils.Wrap(...) loops the index around the array if it would go outside the range

namespace AoC.Days.Day02;

public class Part2 : Solution
{
    public override object? Solve(Input input)
    {
        string pattern = "roygbv";
        string usedCommands = "";

        int lastIndex = 0;
        int total = 0;

        var grouped = input.Text.GroupBy(x => x);

        for (int i = 0; i < grouped.Count(); ++i)
        {
            var nextCommands = grouped.Where(x => !usedCommands.Contains(x.First())).OrderByDescending(x => Utils.Wrap(pattern.IndexOf(x.First()) - lastIndex, 1, pattern.Length)).First();
            char command = nextCommands.First();
            int newIndex = pattern.IndexOf(command);

            total += Utils.Wrap(newIndex - lastIndex, 1, pattern.Length); // First Jump from last command
            total += pattern.Length * (nextCommands.Count() - 1); // All subsequent jumps of the same command are the full pattern length

            usedCommands += command;
            lastIndex = newIndex;
        }

        return total;
    }
}
