namespace Dsa.Chapter15.Solutions;

/// <summary>Section 15.5: minimum spanning trees.</summary>
public static class Section5
{
    /// <summary>
    /// Run Kruskal but stop at k groups; returns the cheapest
    /// edge between two groups.
    /// </summary>
    public static double KruskalClusters<TVertex>(
        Graph<TVertex> graph,
        int k
    )
        where TVertex : notnull
    {
        var groups = new DisjointSet<TVertex>(graph.Vertices());
        int pieces = graph.NumVertices;
        foreach (
            var (u, v, weight) in graph
                .Edges()
                .OrderBy(edge => edge.Weight)
        )
        {
            if (groups.Find(u).Equals(groups.Find(v)))
                continue;
            if (pieces == k)
                // the first edge we refuse to add
                return weight;
            groups.Union(u, v);
            pieces--;
        }
        throw new InvalidOperationException(
            "Not enough edges to keep k groups apart."
        );
    }
    /// <summary>
    /// Groups of '#' cells that touch up, down, left or right,
    /// with a disjoint set.
    /// </summary>
    public static int CountIslands(string[] grid)
    {
        var land = (
            from r in Enumerable.Range(0, grid.Length)
            from c in Enumerable.Range(0, grid[r].Length)
            where grid[r][c] == '#'
            select (r, c)
        ).ToList();
        var groups = new DisjointSet<(int, int)>(land);
        int islands = land.Count;
        foreach (var (r, c) in land)
        {
            foreach (
                var (nr, nc) in new[] { (r + 1, c), (r, c + 1) }
            )
            {
                if (
                    nr < grid.Length
                    && nc < grid[nr].Length
                    && grid[nr][nc] == '#'
                    && groups.Union((r, c), (nr, nc))
                )
                    islands--;
            }
        }
        return islands;
    }
}
