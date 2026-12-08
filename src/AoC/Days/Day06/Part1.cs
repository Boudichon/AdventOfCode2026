// Strategy: Map every id to the list of ids it is connected to (in both directions).
// Corners are the ids with only 2 connections. The edge size is the square root of the number of ids.
// Calculate the amount of steps needed to reach the center from a corner (square edge size - 1)
// Check the connections of every corners at the depth needed to reach the center.
// The center is the only id shared by every corners at that depth.

namespace AoC.Days.Day06;

public class Part1 : Solution
{
    private readonly Dictionary<int, HashSet<int>> Connections = [];

    public override object? Solve(Input input)
    {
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

        // Get the corners and edge size
        var corners = Connections.Where(x => x.Value.Count == 2).Select(x => x.Key);
        int edgeSize = (int)Math.Sqrt(Connections.Count);

        // Check the center depth of every corners and find the Id that is shared by every corners
        HashSet<int> sharedCenterConnections = [];
        foreach (int cornerId in corners)
        {
            var centerDepthConnections = GetConnectionsAtDepth(cornerId, edgeSize - 1);

            if (sharedCenterConnections.Count == 0)
            {
                sharedCenterConnections.UnionWith(centerDepthConnections);
            }
            else
            {
                sharedCenterConnections.IntersectWith(centerDepthConnections);
            }

            if (sharedCenterConnections.Count == 1) break;
        }

        return sharedCenterConnections.Single();
    }

    private void AddConnection(int id, IEnumerable<int> connections)
    {
        if (!Connections.ContainsKey(id))
        {
            Connections[id] = [];
        }

        Connections[id].UnionWith(connections);
    }

    private HashSet<int> GetConnectionsAtDepth(int startingId, int depth)
    {
        HashSet<int> visitedIds = [startingId];
        HashSet<int> idsToVisit = Connections[startingId];

        for (int i = 1; i < depth; ++i)
        {
            // Add the current depth to the visited list so that we don't check them twice
            visitedIds.UnionWith(idsToVisit);

            // Get every connections, (except those already visited)
            idsToVisit = [.. idsToVisit.SelectMany(x => Connections[x]).Except(visitedIds)];
        }

        return idsToVisit;
    }
}
