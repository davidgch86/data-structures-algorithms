namespace Dsa.Chapter15.Solutions;
/// <summary>
/// Section 15.1: what a graph is and how to store it.
/// </summary>
public static class Section1
{
    /// <summary>
    /// How many edges arrive at each vertex of a directed
    /// graph.
    /// </summary>
    public static Dictionary<TVertex, int> InDegrees<TVertex>(
        Graph<TVertex> graph
    )
        where TVertex : notnull
    {
        var result = graph
            .Vertices()
            .ToDictionary(v => v, _ => 0);
        foreach (var (_, v, _) in graph.Edges())
            result[v]++;
        return result;
    }
    /// <summary>
    /// The same directed graph with every edge pointing the
    /// other way.
    /// </summary>
    public static Graph<TVertex> Reverse<TVertex>(
        Graph<TVertex> graph
    )
        where TVertex : notnull
    {
        var result = new Graph<TVertex>(directed: true);
        foreach (TVertex v in graph.Vertices())
            result.AddVertex(v);
        foreach (var (u, v, weight) in graph.Edges())
            result.AddEdge(v, u, weight);
        return result;
    }
}
