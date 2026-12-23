namespace Dsa.Chapter15.Solutions;
/// <summary>
/// Section 15.2: depth-first and breadth-first traversals.
/// </summary>
public static class Section2
{
    /// <summary>
    /// Pieces of an undirected graph: start a traversal from
    /// every vertex not seen yet.
    /// </summary>
    public static int CountComponents<TVertex>(
        Graph<TVertex> graph
    )
        where TVertex : notnull
    {
        var seen = new HashSet<TVertex>();
        int pieces = 0;
        foreach (TVertex v in graph.Vertices())
        {
            if (seen.Contains(v))
                continue;
            seen.UnionWith(Traversal.Bfs(graph, v));
            pieces++;
        }
        return pieces;
    }
    /// <summary>
    /// An undirected graph has a cycle if DFS finds a visited
    /// vertex that is not the parent.
    /// </summary>
    public static bool HasCycle<TVertex>(Graph<TVertex> graph)
        where TVertex : notnull
    {
        var seen = new HashSet<TVertex>();
        foreach (TVertex start in graph.Vertices())
        {
            if (!seen.Add(start))
                continue;
            var stack = new Stack<(
                TVertex Vertex,
                TVertex Parent,
                bool HasParent
            )>([(start, start, false)]);
            while (stack.Count > 0)
            {
                var (u, parent, hasParent) = stack.Pop();
                foreach (TVertex v in graph.Neighbors(u))
                {
                    if (hasParent && v.Equals(parent))
                        continue;
                    if (!seen.Add(v))
                        return true;
                    stack.Push((v, u, true));
                }
            }
        }
        return false;
    }
}
