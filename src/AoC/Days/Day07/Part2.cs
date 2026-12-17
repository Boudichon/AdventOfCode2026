// Strategy: Map every variable to its instruction.
// Find the SHOVEL instruction and continously replace the variables in its instruction by the variable's instructions.
// SO "B is AT 5,5" and "SHOVEL IS -10,-10 from B" becomes "SHOVEL IS -10,-10 from (AT 5,5)"
// Solve the fully expanded SHOVEL instructions
//
// There are some instructions that are impossible. Such as "G is +0,-0 from H" in the example. H is never declared.
// We clean up the instruction list first so that only possible instructions remain.
// To clean up, we remove the lines that contains a variable that is never declared.
// We loop that cleanup until nothing gets removed anymore, it is then clean.

namespace AoC.Days.Day07;

// To reuse Part 1's parsing, either:
//   - derive from it: `public class Part2 : Part1` and make shared methods `protected`, or
//   - put shared code in a Shared.cs file in this folder (e.g. `static class Shared`).
public partial class Part2 : Solution
{
    public const string Shovel = "X";

    public override object? Solve(Input input)
    {
        Dictionary<string, string> instructions = [];

        string[] cleanedLines = CleanImpossibleInstructions(input.Lines);

        // Map a dictionnary of every variables and their instruction
        foreach (string instruction in cleanedLines)
        {
            string name = instruction.Split(' ')[0];
            string definition = instruction[(name.Length + 4)..];
            instructions.Add(name, definition);
        }

        string shovelInstruction = instructions[Shovel];

        // Replace continously replace every variable in the shovel instruction until it is fully expanded
        while (shovelInstruction.Any(char.IsUpper))
        {
            // Replace the previous variables with their instruction. (using the regex so it replaces full words only)
            shovelInstruction = UppercaseRegex().Replace(shovelInstruction, x => $"({instructions[x.Value]})");
        }

        // Loop through every pair of parenthesis and solve it.
        while (shovelInstruction.Contains('('))
        {
            var parenthesis = ParenthesisPairRegex().Match(shovelInstruction).Groups[1].Value;

            var solved = SolveInstruction(parenthesis);

            shovelInstruction = shovelInstruction.Replace($"({parenthesis})", solved);
        }

        // Solve the final one
        return SolveInstruction(shovelInstruction);
    }

    private static string[] CleanImpossibleInstructions(string[] lines)
    {
        string[] cleanedLines = [.. lines];

        while (true)
        {
            // Get the variable names that have instructions
            var declared = cleanedLines.Select(x => x.Split(' ')[0]).ToHashSet();

            // Remove every lines that contains a variable that is not declared
            string[] kept = [.. cleanedLines.Where(line =>
            {
                string name = line.Split(' ')[0];
                string definition = line[(name.Length + 4)..];
                return UppercaseRegex().Matches(definition).All(x => declared.Contains(x.Value));
            })];

            // If nothing is removed, everything is properly cleaned.
            if (kept.Length == cleanedLines.Length) break;
            cleanedLines = kept;
        }

        return cleanedLines;
    }

    private static string SolveInstruction(string instruction)
    {
        // Ex: (at 10379,13888)
        if (instruction.StartsWith("at"))
        {
            return instruction.Replace("at ", "");
        }

        // Ex: (+17,-161 from 10606,13707)
        if (instruction.Contains("from"))
        {
            var values = instruction.Split(" from "); // [+17,-161, 10606,13707]
            int[] offset = [.. values[0].Split(',').Select(int.Parse)];
            int[] coord = [.. values[1].Split(',').Select(int.Parse)];

            return $"{coord[0] + offset[0]},{coord[1] + offset[1]}";
        }

        // Ex: (between 10379,13888 and 10623,13546)
        if (instruction.Contains("between"))
        {
            var coords = instruction.Replace("between ", "").Split(" and ");
            int[] coordA = [.. coords[0].Split(',').Select(int.Parse)];
            int[] coordB = [.. coords[1].Split(',').Select(int.Parse)];

            return $"{((coordB[0] - coordA[0]) / 2) + coordA[0]},{((coordB[1] - coordA[1]) / 2) + coordA[1]}";
        }

        throw new ArgumentException();
    }

    [GeneratedRegex(@"\b[A-Z]+\b")]
    private static partial Regex UppercaseRegex();

    // Pairs of parenthesis that does not contain another pair of parenthesis inside
    [GeneratedRegex(@"\(([^()]*)\)")]
    private static partial Regex ParenthesisPairRegex();
}
