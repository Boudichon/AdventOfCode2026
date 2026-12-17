namespace AoC.Days.Day09;

public class Part1 : Solution
{
    const string ConnectsDown = "F7|";
    const string ConnectsLeft = "7-J";
    const string ConnectsUp = "|LJ";
    const string ConnectsRight = "-FL";

    public override object? Solve(Input input)
    {
        Grid<char> grid = input.Grid.Clone();

        bool somethingChanged;

        do
        {
            somethingChanged = false;

            foreach (Point point in grid.Points)
            {
                char? deduced = DeduceFromPoint(grid, point);

                if (deduced.HasValue)
                {
                    somethingChanged = true;

                    grid[point] = deduced.Value;
                }
            }
        } while (somethingChanged);

        return CountPrintTime(grid);
    }

    private static long CountPrintTime(Grid<char> grid)
    {
        char[] parts = ['|', '-', 'F', '7', 'L', 'J'];
        int[] times = [2, 3, 5, 7, 11, 13];

        long total = 0;

        foreach (Point point in grid.Points)
        {
            int indexOfPart = parts.IndexOf(grid[point]);

            if (indexOfPart >= 0)
            {
                int positionFactor = 1 + point.Y + (point.X * 1000);

                total += times[indexOfPart] * positionFactor;
            }
        }

        return total;
    }

    private static char? DeduceFromPoint(Grid<char> grid, Point point)
    {
        if (grid[point] == '.')
        {

            Point above = point + Point.Up;
            Point right = point + Point.Right;
            Point below = point + Point.Down;
            Point left = point + Point.Left;

            bool[] possibleConnections = [
                grid.InBounds(above) && (ConnectsDown.Contains(grid[above]) || grid[above] == '.'),
                grid.InBounds(right) && (ConnectsLeft.Contains(grid[right]) || grid[right] == '.'),
                grid.InBounds(below) && (ConnectsUp.Contains(grid[below]) || grid[below] == '.'),
                grid.InBounds(left) && (ConnectsRight.Contains(grid[left]) || grid[left] == '.'),
            ];

            bool[] guaranteedConnections = [
                grid.InBounds(above) && ConnectsDown.Contains(grid[above]),
                grid.InBounds(right) && ConnectsLeft.Contains(grid[right]),
                grid.InBounds(below) && ConnectsUp.Contains(grid[below]),
                grid.InBounds(left) && ConnectsRight.Contains(grid[left]),
            ];

            if (possibleConnections.Count(x => x) == 2)
            {
                return GetConnectionChar(possibleConnections);
            }
            else if (guaranteedConnections.Count(x => x) == 2)
            {
                return GetConnectionChar(guaranteedConnections);
            }
        }

        return null;
    }

    private static char GetConnectionChar(bool[] connections)
    {
        // |
        if (connections[0] && connections[2]) return '|';
        // L
        if (connections[0] && connections[1]) return 'L';
        // J
        if (connections[0] && connections[3]) return 'J';
        // F
        if (connections[1] && connections[2]) return 'F';
        // -
        if (connections[1] && connections[3]) return '-';
        // 7
        if (connections[2] && connections[3]) return '7';

        throw new Exception("Incorrect connections");
    }
}
