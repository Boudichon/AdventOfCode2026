namespace AoC.Days.Day06;

// To reuse Part 1's parsing, either:
//   - derive from it: `public class Part2 : Part1` and make shared methods `protected`, or
//   - put shared code in a Shared.cs file in this folder (e.g. `static class Shared`).
public class Part2_v1 : Solution
{
    private readonly Dictionary<int, HashSet<int>> Connections = [];

    public override object? Solve(Input input)
    {
        /* --- IDEA --- */
        // Map every Id with a list of connections.
        // Check the depth distance of points 1,2,3 starting from 2026.
        // Triangulate the position of 2026 based on the distance between 1,2,3 and their coordinates
        /* --- IDEA --- */

        /* --- EXAMPLE ---
        const int startingId = 7;
        Point[] coords = [new(11, 20), new(10, 22), new(12, 20)];
        --- EXAMPLE --- */

        const int startingId = 2026;
        Point[] coords = [new(47, 30), new(29, 59), new(56, 35)];

        // Map every Ids in the Connections dictionnary
        foreach (string line in input.Lines)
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

        int[] depths = new int[3];
        int currentDepth = 0;
        HashSet<int> visitedIds = [startingId];
        HashSet<int> idsToVisit = [startingId];

        // Get the depths of Ids 1,2,3
        while (depths.Any(x => x == 0))
        {
            // Check the current layer first
            for (int i = 0; i < 3; ++i)
            {
                if (idsToVisit.Contains(i + 1)) depths[i] = currentDepth;
            }

            idsToVisit = [.. idsToVisit.SelectMany(x => Connections[x]).Except(visitedIds)];
            visitedIds.UnionWith(idsToVisit);
            ++currentDepth;
        }

        // Get every possible coords from
        var c1 = GetCoordsAtDepth(coords[0], depths[0]);
        var c2 = GetCoordsAtDepth(coords[1], depths[1]);
        var c3 = GetCoordsAtDepth(coords[2], depths[2]);

        var sharedCoords = c1.Intersect(c2).Intersect(c3);

        sharedCoords.Dump();

        var coordinates = sharedCoords.Single();

        return coordinates.X + "," + coordinates.Y;
    }

    private void AddConnection(int id, IEnumerable<int> connections)
    {
        if (!Connections.ContainsKey(id))
        {
            Connections[id] = [];
        }

        Connections[id].UnionWith(connections);
    }

    private static HashSet<Point> GetCoordsAtDepth(Point startingCoord, int depth)
    {
        HashSet<Point> potentialPoints = [];

        for (int xOffset = -depth; xOffset <= depth; ++xOffset)
        {
            var yOffset = depth - Math.Abs(xOffset);

            potentialPoints.Add(new(startingCoord.X + xOffset, startingCoord.Y + yOffset));
            potentialPoints.Add(new(startingCoord.X + xOffset, startingCoord.Y - yOffset));
        }

        return potentialPoints;
    }
}
