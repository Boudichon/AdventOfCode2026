// Strategy: treat the colors as a wheel (r-o-y-g-b-v). For each color, add how many
// steps forward it takes to reach it from the previous one (same color = a full lap).
//
// Utils.Wrap(...) loops the index around the array if it would go outside the range

namespace AoC.Days.Day02;

public class Part1 : Solution
{
    public override object? Solve(Input input)
    {
        string pattern = "roygbv";
        int lastIndex = 0;
        int total = 0;

        foreach (char c in input.Text)
        {
            int newIndex = pattern.IndexOf(c);

            int diff = newIndex - lastIndex;

            total += Utils.Wrap(diff, 1, pattern.Length);
            lastIndex = newIndex;
        }

        return total;
    }
}
