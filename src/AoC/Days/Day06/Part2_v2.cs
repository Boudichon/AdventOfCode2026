namespace AoC.Days.Day06;

// To reuse Part 1's parsing, either:
//   - derive from it: `public class Part2 : Part1` and make shared methods `protected`, or
//   - put shared code in a Shared.cs file in this folder (e.g. `static class Shared`).
public class Part2_v2 : Solution
{
    /* --- EXAMPLE --- */
    // private readonly int StartingId = 7;
    // private readonly Point[] Coords = [new(11, 20), new(10, 22), new(12, 20)];
    /* --- EXAMPLE --- */

    private readonly int StartingId = 2026;
    private readonly Point[] Coords = [new(47, 30), new(29, 59), new(56, 35)];

    private readonly Dictionary<int, HashSet<int>> Connections = [];

    public override object? Solve(Input input)
    {
        // Map every Ids in the Connections dictionnary
        MapConnections(input.Lines);

        // Unfold the grid
        var grid = UnfoldGrid();
        bool isGridCorrect = false;

        // Try the grid in all 4 rotations, then mirror it and try all 4 rotations again.
        for (int i = 0; i < 2; ++i)
        {
            for (int j = 0; j < 4; ++j)
            {
                isGridCorrect = IsGridCorrect(grid);

                if (isGridCorrect) break;

                grid = RotateClockwise(grid);
            }

            if (isGridCorrect) break;

            grid = MirrorHorizontal(grid);
        }

        isGridCorrect.Dump();

        // Calculate offset
        var idOneY = grid.FindIndex(x => x.Contains(1));
        var idOneX = grid[idOneY].IndexOf(1);

        Point idOne = new(idOneX, idOneY);

        Point offset = Coords[0] - idOne;

        var y = grid.FindIndex(x => x.Contains(StartingId));
        var x = grid[y].IndexOf(StartingId);

        return $"{x + offset.X},{y + offset.Y}";
    }

    static List<List<int>> RotateClockwise(List<List<int>> grid)
    {
        int edgeSize = grid.Count;

        return Enumerable.Range(0, edgeSize).Select(c => Enumerable.Range(0, edgeSize).Select(r => grid[edgeSize - 1 - r][c]).ToList()).ToList();
    }

    static List<List<int>> MirrorHorizontal(List<List<int>> grid)
    {
        return grid.Select(row => row.Reverse<int>().ToList()).ToList();
    }

    private bool IsGridCorrect(List<List<int>> grid)
    {
        Point distanceOneTwo = Coords[1] - Coords[0];
        Point distanceOneThree = Coords[2] - Coords[0];

        var idOneY = grid.FindIndex(x => x.Contains(1));
        var idOneX = grid[idOneY].IndexOf(1);

        Point idOne = new(idOneX, idOneY);

        Point idTwoCheck = idOne + distanceOneTwo;
        Point idThreeCheck = idOne + distanceOneThree;

        if (idTwoCheck.Y >= grid.Count || idTwoCheck.X >= grid.Count || idThreeCheck.Y >= grid.Count || idThreeCheck.X >= grid.Count) return false;
        if (idTwoCheck.Y < 0 || idTwoCheck.X < 0 || idThreeCheck.Y < 0 || idThreeCheck.X < 0) return false;

        if (grid[idTwoCheck.Y][idTwoCheck.X] != 2) return false;
        if (grid[idThreeCheck.Y][idThreeCheck.X] != 3) return false;
        return true;
    }

    private void MapConnections(string[] lines)
    {
        foreach (string line in lines)
        {
            string[] instructions = line.Split('-');

            int id = int.Parse(instructions[0]);
            var connectedIds = instructions[1].Split(',').Select(int.Parse);

            AddConnection(id, connectedIds);

            foreach (int connection in connectedIds)
            {
                AddConnection(connection, [id]);
            }
        }
    }

    private List<List<int>> UnfoldGrid()
    {
        // Start top left on any corner, place the first value and it's two neighbors randomly.
        // Loop on every Y currently in the grid, from bottom to top.
        // Place the Right value by comparing the potential neighbors with the top right id's neighbors
        // Place the remaining neighbor down. (create the row if it's missing)

        int edgeSize = (int)Math.Sqrt(Connections.Count);
        int startingId = Connections.Where(x => x.Value.Count == 2).Select(x => x.Key).First();

        HashSet<int> handledIds = [startingId, .. Connections[startingId]];

        // Place the first 3 values
        List<List<int>> grid = [[startingId, Connections[startingId].Order().First()], [Connections[startingId].Order().Last()]];

        while (grid.Last().Count != edgeSize)
        {
            for (int y = grid.Count - 1; y >= 0; --y)
            {
                if (grid[y].Count == edgeSize) continue;

                var neighbors = Connections[grid[y].Last()].Except(handledIds);

                int rightId;

                if (neighbors.Count() == 1)
                {
                    rightId = neighbors.Single();
                }
                else
                {
                    var topNeighbors = Connections[grid[y - 1].Last()].Except(handledIds);

                    rightId = topNeighbors.Intersect(neighbors).Single();
                }

                grid[y].Add(rightId);
                handledIds.Add(rightId);
            }

            var bottomLeftNeighbors = Connections[grid.Last().First()].Except(handledIds);

            if (bottomLeftNeighbors.Count() == 1)
            {
                var newId = bottomLeftNeighbors.Single();

                grid.Add([newId]);
                handledIds.Add(newId);
            }
        }

        return grid;
    }

    private void AddConnection(int id, IEnumerable<int> connections)
    {
        if (!Connections.ContainsKey(id))
        {
            Connections[id] = [];
        }

        Connections[id].UnionWith(connections);
    }
}
