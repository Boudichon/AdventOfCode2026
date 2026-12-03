namespace AoC.Days.Day00;

// An optimization attempt (created with `aoc try 0 2`): count how many times each
// number has been seen, so each number only needs one lookup. O(n).
// Part2.cs is untouched, so `aoc 0 2 --all` checks both give the same answer.
public class Part2_v2 : Part1
{
    public override object? Solve(Input input)
    {
        var seen = new Dictionary<int, int>();
        var pairs = 0;
        foreach (var n in Parse(input))
        {
            pairs += seen.GetValueOrDefault(2026 - n);
            seen[n] = seen.GetValueOrDefault(n) + 1;
        }
        return pairs;
    }
}
