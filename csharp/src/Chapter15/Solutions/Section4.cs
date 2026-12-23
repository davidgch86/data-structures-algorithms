namespace Dsa.Chapter15.Solutions;

/// <summary>Section 15.4: shortest paths.</summary>
public static class Section4
{
    /// <summary>
    /// Dijkstra on an adjacency matrix (0 = no edge); scans for
    /// the closest vertex: O(V²).
    /// </summary>
    public static double[] DijkstraMatrix(
        double[,] matrix,
        int source
    )
    {
        int n = matrix.GetLength(0);
        var distance = Enumerable
            .Repeat(double.PositiveInfinity, n)
            .ToArray();
        var done = new bool[n];
        distance[source] = 0;
        for (int step = 0; step < n; step++)
        {
            int u = Enumerable
                .Range(0, n)
                .Where(v => !done[v])
                .MinBy(v => distance[v]);
            if (double.IsPositiveInfinity(distance[u]))
                // the rest cannot be reached
                break;
            done[u] = true;
            for (int v = 0; v < n; v++)
            {
                if (
                    matrix[u, v] > 0
                    && distance[u] + matrix[u, v] < distance[v]
                )
                    distance[v] = distance[u] + matrix[u, v];
            }
        }
        return distance;
    }
    /// <summary>
    /// Shortest paths that also work with negative weights:
    /// relax every edge n - 1 times.
    /// </summary>
    public static double[] BellmanFord(
        int n,
        IList<(int From, int To, double Weight)> edges,
        int source
    )
    {
        var distance = Enumerable
            .Repeat(double.PositiveInfinity, n)
            .ToArray();
        distance[source] = 0;
        for (int round = 0; round < n - 1; round++)
        {
            foreach (var (u, v, weight) in edges)
            {
                if (distance[u] + weight < distance[v])
                    distance[v] = distance[u] + weight;
            }
        }
        foreach (var (u, v, weight) in edges)
        {
            if (distance[u] + weight < distance[v])
                throw new InvalidOperationException(
                    "Negative cycle."
                );
        }
        return distance;
    }
}
