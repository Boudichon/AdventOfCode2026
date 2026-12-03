namespace AoC.Days.Day00;

// The first, straightforward attempt: check every pair. O(n²).
public class Part2 : Part1
{
    public override object? Solve(Input input)
    {
        var numbers = Parse(input);
        var pairs = 0;
        for (var i = 0; i < numbers.Length; i++)
        for (var j = i + 1; j < numbers.Length; j++)
            if (numbers[i] + numbers[j] == 2026)
                pairs++;
        return pairs;
    }
}
