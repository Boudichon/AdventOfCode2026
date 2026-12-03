namespace AoC.Days.Day00;

// Sample day showing how the framework works. Puzzle (made up):
//   Part 1: the input is one number per line. What is their sum?
//   Part 2: how many pairs of numbers add up to 2026?
// Delete this folder (and Inputs/day00.txt) whenever you like.
public class Part1 : Solution
{
    public override object? Solve(Input input)
    {
        return Parse(input).Sum();
    }

    // `protected` so Part2 (which derives from Part1) can reuse the parsing.
    protected static int[] Parse(Input input) => input.Ints();
}
