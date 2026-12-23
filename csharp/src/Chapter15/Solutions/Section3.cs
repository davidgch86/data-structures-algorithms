namespace Dsa.Chapter15.Solutions;

/// <summary>Section 15.3: applications of traversals.</summary>
public static class Section3
{
    /// <summary>
    /// Kahn's algorithm: repeatedly take a vertex with no edges
    /// arriving. Fails on a cycle.
    /// </summary>
    public static List<TVertex> TopologicalSort<TVertex>(
        Graph<TVertex> graph
    )
        where TVertex : notnull
    {
        var remaining = Section1.InDegrees(graph);
        var ready = new Queue<TVertex>(
            graph.Vertices().Where(v => remaining[v] == 0)
        );
        var order = new List<TVertex>();
        while (ready.Count > 0)
        {
            TVertex u = ready.Dequeue();
            order.Add(u);
            foreach (TVertex v in graph.Neighbors(u))
            {
                if (--remaining[v] == 0)
                    ready.Enqueue(v);
            }
        }
        if (order.Count < graph.NumVertices)
            throw new InvalidOperationException(
                "The graph has a cycle."
            );
        return order;
    }
    /// <summary>
    /// Can the vertices be painted with two colors so no edge
    /// joins two of the same color?
    /// </summary>
    public static bool IsBipartite<TVertex>(
        Graph<TVertex> graph
    )
        where TVertex : notnull
    {
        var color = new Dictionary<TVertex, int>();
        foreach (TVertex start in graph.Vertices())
        {
            if (!color.TryAdd(start, 0))
                continue;
            var pending = new Queue<TVertex>([start]);
            while (pending.Count > 0)
            {
                TVertex u = pending.Dequeue();
                foreach (TVertex v in graph.Neighbors(u))
                {
                    if (color.TryAdd(v, 1 - color[u]))
                        pending.Enqueue(v);
                    else if (color[v] == color[u])
                        return false;
                }
            }
        }
        return true;
    }
}
