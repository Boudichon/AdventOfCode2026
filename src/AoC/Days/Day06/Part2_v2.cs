namespace AoC.Days.Day06;

// To reuse Part 1's parsing, either:
//   - derive from it: `public class Part2 : Part1` and make shared methods `protected`, or
//   - put shared code in a Shared.cs file in this folder (e.g. `static class Shared`).
public class Part2_v2 : Solution
{
    private readonly Dictionary<int, HashSet<int>> Connections = [];

    public override object? Solve(Input input)
    {
        /* --- EXAMPLE --- */
        const int startingId = 7;
        Point[] coords = [new(11, 20), new(10, 22), new(12, 20)];
        /* --- EXAMPLE --- */

        // const int startingId = 2026;
        // Point[] coords = [new(47, 30), new(29, 59), new(56, 35)];

        // Map every Ids in the Connections dictionnary
        MapConnections(input.Lines);

        var grid = MapOutGrid();

        return 0;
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

    private List<List<int>> MapOutGrid()
    {
        // Start top left on any corner, place the first value and it's two neighbors randomly.
        // Loop on every Y currently in the grid, from bottom to top.
        // Place the Right value by comparing the potential neighbors with the top right id's neighbors
        // Place the remaining neighbor down. (create the row if it's missing)


        int edgeSize = (int)Math.Sqrt(Connections.Count);
        int startingId = Connections.Where(x => x.Value.Count == 2).Select(x => x.Key).First();

        HashSet<int> handledIds = [startingId, ..Connections[startingId]];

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
