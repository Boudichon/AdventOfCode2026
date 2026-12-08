// Strategy: for every pair of trees on the same row, look straight down by the same distance.
// If both of those spots are trees, the four trees form a square.

namespace AoC.Days.Day03;

public class Part1 : Solution
{
    public override object? Solve(Input input)
    {
        int total = 0;

        var trees = input.Grid.FindAll('#');

        foreach (Point tree in trees)
        {
            var treesInLine = trees.Where(point => point.Y == tree.Y && point.X > tree.X);

            foreach (Point treeInLine in treesInLine)
            {
                int bottomEdgeX = tree.Y + (treeInLine.X - tree.X);

                if (bottomEdgeX < input.Grid.Height && IsTree(input.Grid[tree.X, bottomEdgeX]) && IsTree(input.Grid[treeInLine.X, bottomEdgeX]))
                {
                    ++total;
                }
            }
        }

        return total;
    }

    private static bool IsTree(char c) => c == '#';
}
