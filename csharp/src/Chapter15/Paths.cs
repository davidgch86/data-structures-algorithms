namespace Dsa.Chapter15;

/// <summary>Shortest paths with Dijkstra's algorithm.</summary>
public static class Paths
{
    /// <summary>
    /// Distance from source to every vertex, and the parent of
    /// each one on its shortest path.
    /// Weights must not be negative. O((V + E) log V) with a
    /// priority queue.
    /// </summary>
    public static (
        Dictionary<TVertex, double> Distance,
        Dictionary<TVertex, TVertex> Parent
    ) Dijkstra<TVertex>(Graph<TVertex> graph, TVertex source)
        where TVertex : notnull
    {
        var distance = graph
            .Vertices()
            .ToDictionary(v => v, _ => double.PositiveInfinity);
        // the source has no parent
        var parent = new Dictionary<TVertex, TVertex>();
        var seen = new HashSet<TVertex>();
        distance[source] = 0;
        var queue = new PriorityQueue<TVertex, double>([
            (source, 0.0),
        ]);
        while (queue.Count > 0)
        {
            // the closest vertex not yet finished
            TVertex u = queue.Dequeue();
            if (!seen.Add(u))
                // an old, longer entry for u: skip it
                continue;
            foreach (
                var (v, weight) in graph.WeightedNeighbors(u)
            )
            {
                if (weight < 0)
                    throw new ArgumentException(
                        "Negative weight."
                    );
                if (
                    !seen.Contains(v)
                    && distance[u] + weight < distance[v]
                )
                {
                    // relax: a shorter way to reach v
                    distance[v] = distance[u] + weight;
                    parent[v] = u;
                    queue.Enqueue(v, distance[v]);
                }
            }
        }
        return (distance, parent);
    }
    /// <summary>
    /// Walk the parents back from target, then reverse. An
    /// empty list means there is no path.
    /// </summary>
    public static List<TVertex> PathTo<TVertex>(
        Dictionary<TVertex, TVertex> parent,
        TVertex source,
        TVertex target
    )
        where TVertex : notnull
    {
        var path = new List<TVertex> { target };
        while (!path[^1].Equals(source))
        {
            // unreachable, or not in the graph
            if (!parent.TryGetValue(path[^1], out var previous))
                return [];
            path.Add(previous);
        }
        path.Reverse();
        return path;
    }
}
