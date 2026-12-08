// Strategy: Group every ids together. Order (descending) the list of groups by how many times they appear. Take the first 3 and multiply them.

namespace AoC.Days.Day01;

public class Part1 : Solution
{
    public override object? Solve(Input input)
    {
        var ids = input.Ints();

        return ids.GroupBy(x => x).OrderByDescending(x => x.Count()).Select(x => x.First()).Take(3).Aggregate((a, b) => a * b);
    }
}
