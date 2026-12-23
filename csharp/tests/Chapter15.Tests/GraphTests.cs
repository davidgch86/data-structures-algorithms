using Dsa.Chapter15.Solutions;

namespace Dsa.Chapter15.Tests;

public class GraphTests
{
    private static Graph<int> RandomGraph(
        int seed,
        int n = 30,
        int m = 80
    )
    {
        var rng = new Random(seed);
        var g = new Graph<int>();
        for (int v = 0; v < n; v++)
            g.AddVertex(v);
        for (int i = 0; i < m; i++)
        {
            int u = rng.Next(n),
                v = rng.Next(n - 1);
            if (v >= u)
                v++;
            g.AddEdge(u, v, rng.Next(1, 51));
        }
        return g;
    }

    [Fact]
    public void TraversalsVisitEachReachableVertexOnce()
    {
        var g = RandomGraph(1);
        var dfs = Traversal.Dfs(g, 0);
        var bfs = Traversal.Bfs(g, 0);
        Assert.Equal(dfs.Count, dfs.Distinct().Count());
        Assert.Equal(dfs.Order(), bfs.Order());
    }

    [Fact]
    public void DijkstraMatchesFloydWarshall()
    {
        for (int seed = 0; seed < 5; seed++)
        {
            var g = RandomGraph(seed, 15, 30);
            var matrix = new double[15, 15];
            for (int i = 0; i < 15; i++)
                for (int j = 0; j < 15; j++)
                    matrix[i, j] =
                        i == j ? 0 : double.PositiveInfinity;
            foreach (var (u, v, w) in g.Edges())
            {
                foreach (var (a, b) in new[] { (u, v), (v, u) })
                    matrix[a, b] = Math.Min(matrix[a, b], w);
            }
            var all = Challenges.FloydWarshall(matrix);
            var (distance, parent) = Paths.Dijkstra(g, 0);
            for (int v = 0; v < 15; v++)
            {
                Assert.Equal(all[0, v], distance[v]);
                if (!double.IsPositiveInfinity(distance[v]))
                {
                    var path = Paths.PathTo(parent, 0, v);
                    Assert.Equal(0, path[0]);
                    Assert.Equal(v, path[^1]);
                }
            }
        }
    }

    [Fact]
    public void KruskalAndPrimAgree()
    {
        for (int seed = 0; seed < 5; seed++)
        {
            var g = RandomGraph(seed);
            var k = Spanning.Kruskal(g);
            var p = Spanning.Prim(g, 0);
            if (k.Count == g.NumVertices - 1)
                Assert.Equal(
                    k.Sum(e => e.Weight),
                    p.Sum(e => e.Weight)
                );
        }
    }

    [Fact]
    public void DisjointSetMerges()
    {
        var ds = new DisjointSet<int>(Enumerable.Range(0, 6));
        Assert.True(
            ds.Union(0, 1) && ds.Union(2, 3) && ds.Union(1, 3)
        );
        Assert.False(ds.Union(0, 2));
        Assert.Equal(ds.Find(0), ds.Find(3));
        Assert.NotEqual(ds.Find(4), ds.Find(5));
    }

    [Fact]
    public void PathToTellsUnreachableFromTheSource()
    {
        var g = new Graph<string>(directed: true);
        g.AddEdge("a", "b");
        g.AddVertex("c");
        var (_, parent) = Paths.Dijkstra(g, "a");
        Assert.Equal(
            ["a", "b"],
            Paths.PathTo(parent, "a", "b")
        );
        Assert.Equal(["a"], Paths.PathTo(parent, "a", "a"));
        // c is in the graph but has no way in; z isn't in it
        Assert.Empty(Paths.PathTo(parent, "a", "c"));
        Assert.Empty(Paths.PathTo(parent, "a", "z"));
    }

    [Fact]
    public void DijkstraRejectsNegativeWeight()
    {
        var g = new Graph<string>();
        g.AddEdge("a", "b", -1);
        Assert.Throws<ArgumentException>(
            () => Paths.Dijkstra(g, "a")
        );
    }
}
