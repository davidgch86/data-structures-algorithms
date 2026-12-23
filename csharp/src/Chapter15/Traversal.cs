namespace Dsa.Chapter15;

/// <summary>Depth-first and breadth-first traversals.</summary>
public static class Traversal
{
    /// <summary>
    /// Go as deep as possible along each path before backing up
    /// (like pre-order in a tree).
    /// </summary>
    public static List<TVertex> Dfs<TVertex>(
        Graph<TVertex> graph,
        TVertex start
    )
        where TVertex : notnull
    {
        var visited = new HashSet<TVertex>();
        var order = new List<TVertex>();

        void Visit(TVertex u)
        {
            visited.Add(u);
            order.Add(u);
            foreach (TVertex v in graph.Neighbors(u))
            {
                if (!visited.Contains(v))
                    Visit(v);
            }
        }

        Visit(start);
        return order;
    }
    /// <summary>
    /// Visit all neighbors first, then their neighbors (like
    /// level order in a tree).
    /// </summary>
    public static List<TVertex> Bfs<TVertex>(
        Graph<TVertex> graph,
        TVertex start
    )
        where TVertex : notnull
    {
        var visited = new HashSet<TVertex> { start };
        var order = new List<TVertex>();
        var pending = new Queue<TVertex>([start]);
        while (pending.Count > 0)
        {
            TVertex u = pending.Dequeue();
            order.Add(u);
            foreach (TVertex v in graph.Neighbors(u))
            {
                // mark when queued, so nobody queues it twice
                if (visited.Add(v))
                    pending.Enqueue(v);
            }
        }
        return order;
    }
}
