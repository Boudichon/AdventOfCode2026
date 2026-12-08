// Strategy: Group every ids together. Order (ascending) the list of groups by how many times they appear. Take the first 3 and multiply them.

namespace AoC.Days.Day01;

public class Part2 : Solution
{
    public override object? Solve(Input input)
    {
        var ids = input.Ints();

        return ids.GroupBy(x => x).OrderBy(x => x.Count()).Select(x => x.First()).Take(3).Aggregate((a, b) => a * b);
    }
}
