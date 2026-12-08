// Strategy: Consider every tree as a potential top left.
// Check every other trees to the right and at or below the top left tree, and consider them a potential top right.
// Calculate the position of the other 2 trees to complete the square.
// If both positions have trees, it's a square.

namespace AoC.Days.Day03;

public class Part2 : Solution
{
    public override object? Solve(Input input)
    {
        int total = 0;

        var trees = input.Grid.FindAll('#');

        foreach (Point topLeft in trees)
        {
            // List every potential top rights
            var topRights = trees.Where(otherTree =>
            {
                var direction = otherTree - topLeft;

                return direction.X > 0 && direction.Y >= 0;
            });

            foreach (Point topRight in topRights)
            {
                // Find bottomLeft
                int xBottomLeft = topLeft.X - (topRight.Y - topLeft.Y);
                int yBottomLeft = topLeft.Y + (topRight.X - topLeft.X);

                // Find bottomRight
                int xBottomRight = topRight.X - (topRight.Y - topLeft.Y);
                int yBottomRight = topRight.Y + (topRight.X - topLeft.X);

                if (xBottomLeft < 0 || yBottomLeft < 0 || xBottomRight < 0 || yBottomRight < 0) continue;
                if (xBottomLeft >= input.Grid.Width || yBottomLeft >= input.Grid.Height || xBottomRight >= input.Grid.Width || yBottomRight >= input.Grid.Height) continue;

                // Both corners are trees
                if (IsTree(input.Grid[xBottomLeft, yBottomLeft]) && IsTree(input.Grid[xBottomRight, yBottomRight]))
                {
                    ++total;
                }
            }
        }

        return total;
    }

    private static bool IsTree(char c) => c == '#';
}
