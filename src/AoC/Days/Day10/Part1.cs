namespace AoC.Days.Day10;

public class Part1 : Solution
{
    public override object? Solve(Input input)
    {
        long total = 1;

        foreach (string[] block in input.BlockLines)
        {
            long subtotal = 0;
            Grid<char> grid = Grid.FromLines(block);
            List<Point> robots = grid.FindAll('@');

            foreach (Point robot in robots)
            {
                // Point robot = robots[1];
                HashSet<Point> visited = [robot];

                int depth = 1;
                bool found = false;

                HashSet<Point> nextStartingPoints = [.. robot.Neighbors4().Where(grid.InBounds).Where(x => grid[x] == '.' || grid[x] == 'S').Except(visited)];

                while (!found)
                {
                    // if(nextStartingPoints.Count == 0) return 0;
                    if (nextStartingPoints.Any(x => grid[x] == 'S'))
                    {
                        found = true;
                    }
                    else
                    {
                        ++depth;
                        visited.UnionWith(nextStartingPoints);
                        nextStartingPoints = [.. nextStartingPoints.SelectMany(x => x.Neighbors4().Where(grid.InBounds).Where(x => grid[x] == '.' || grid[x] == 'S').Except(visited))];
                    }

                    if(nextStartingPoints.Count == 0) throw new Exception("empty array");
                }

                subtotal += depth;
            }

            total *= subtotal;
        }

        return total;
    }
}
