namespace Dsa.Chapter15;
/// <summary>
/// Union-find: which group is each item in? Groups only ever
/// merge.
/// </summary>
public class DisjointSet<T>
    where T : notnull
{
    private readonly Dictionary<T, T> parent;
    private readonly Dictionary<T, int> size;

    public DisjointSet(IEnumerable<T> items)
    {
        // every item starts as its own group
        parent = items.ToDictionary(item => item, item => item);
        size = parent.Keys.ToDictionary(item => item, _ => 1);
    }
    /// <summary>
    /// The representative of item's group, flattening the path
    /// on the way (path compression).
    /// </summary>
    public T Find(T item)
    {
        T root = item;
        while (!parent[root].Equals(root))
            root = parent[root];
        while (!parent[item].Equals(root))
            (parent[item], item) = (root, parent[item]);
        return root;
    }
    /// <summary>
    /// Merge the groups of a and b. False if they were already
    /// together.
    /// </summary>
    public bool Union(T a, T b)
    {
        T ra = Find(a),
            rb = Find(b);
        if (ra.Equals(rb))
            return false;
        if (size[ra] < size[rb])
            (ra, rb) = (rb, ra);
        // the smaller group hangs from the larger
        parent[rb] = ra;
        size[ra] += size[rb];
        return true;
    }
}
/// <summary>
/// Minimum spanning trees: Kruskal with a disjoint set, and
/// Prim with a priority queue.
/// </summary>
public static class Spanning
{
    /// <summary>
    /// Take the cheapest edges first, skipping any edge that
    /// would close a cycle.
    /// </summary>
    public static List<(
        TVertex From,
        TVertex To,
        double Weight
    )> Kruskal<TVertex>(Graph<TVertex> graph)
        where TVertex : notnull
    {
        var groups = new DisjointSet<TVertex>(graph.Vertices());
        var tree = new List<(TVertex, TVertex, double)>();
        foreach (
            var (u, v, weight) in graph
                .Edges()
                .OrderBy(edge => edge.Weight)
        )
        {
            // u and v were in different groups
            if (groups.Union(u, v))
                tree.Add((u, v, weight));
        }
        return tree;
    }
    /// <summary>
    /// Grow one tree from start, always adding the cheapest
    /// edge that reaches a new vertex.
    /// </summary>
    public static List<(
        TVertex From,
        TVertex To,
        double Weight
    )> Prim<TVertex>(Graph<TVertex> graph, TVertex start)
        where TVertex : notnull
    {
        var inTree = new HashSet<TVertex> { start };
        var tree = new List<(TVertex, TVertex, double)>();
        var queue =
            new PriorityQueue<
                (TVertex From, TVertex To, double Weight),
                double
            >();
        foreach (var (v, w) in graph.WeightedNeighbors(start))
            queue.Enqueue((start, v, w), w);
        while (
            queue.Count > 0 && inTree.Count < graph.NumVertices
        )
        {
            var (u, v, weight) = queue.Dequeue();
            if (!inTree.Add(v))
                continue;
            tree.Add((u, v, weight));
            foreach (
                var (w, cost) in graph.WeightedNeighbors(v)
            )
            {
                if (!inTree.Contains(w))
                    queue.Enqueue((v, w, cost), cost);
            }
        }
        return tree;
    }
}
