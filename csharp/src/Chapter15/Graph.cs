namespace Dsa.Chapter15;

/// <summary>
/// Vertices of any type; edges with a weight; directed or
/// undirected.
/// </summary>
public class Graph<TVertex>(bool directed = false)
    where TVertex : notnull
{
    private readonly Dictionary<
        TVertex,
        List<(TVertex To, double Weight)>
    > adjacent = [];
    // Dictionary does not promise an order
    private readonly List<TVertex> order = [];
    private readonly List<(
        TVertex From,
        TVertex To,
        double Weight
    )> edges = [];

    public bool Directed => directed;
    public int NumVertices => order.Count;
    public int NumEdges => edges.Count;

    public void AddVertex(TVertex v)
    {
        if (adjacent.TryAdd(v, []))
            order.Add(v);
    }

    public void AddEdge(
        TVertex u,
        TVertex v,
        double weight = 1.0
    )
    {
        AddVertex(u);
        AddVertex(v);
        adjacent[u].Add((v, weight));
        if (!directed)
            // an undirected edge goes both ways
            adjacent[v].Add((u, weight));
        edges.Add((u, v, weight));
    }

    public List<TVertex> Vertices() => [.. order];

    public List<(
        TVertex From,
        TVertex To,
        double Weight
    )> Edges() => [.. edges];

    public List<TVertex> Neighbors(TVertex v) =>
        [.. adjacent[v].Select(edge => edge.To)];

    public List<(TVertex To, double Weight)> WeightedNeighbors(
        TVertex v
    ) => [.. adjacent[v]];

    /// <summary>
    /// Edges leaving v (for an undirected graph, all the edges
    /// that touch v).
    /// </summary>
    public int Degree(TVertex v) => adjacent[v].Count;

    /// <summary>
    /// matrix[i, j] is the weight of the edge from vertex i to
    /// vertex j, or 0 if there is none.
    /// </summary>
    public double[,] AdjacencyMatrix()
    {
        var index = order
            .Select((v, i) => (v, i))
            .ToDictionary(p => p.v, p => p.i);
        var matrix = new double[order.Count, order.Count];
        foreach (TVertex u in order)
        {
            foreach (var (v, weight) in adjacent[u])
                matrix[index[u], index[v]] = weight;
        }
        return matrix;
    }
}
