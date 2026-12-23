using Dsa.Chapter15.Solutions;

namespace Dsa.Chapter15.Tests;

public class SolutionsTests
{
    private const double Inf = double.PositiveInfinity;

    private static Graph<T> Build<T>(
        bool directed,
        params (T, T)[] edges
    )
        where T : notnull
    {
        var g = new Graph<T>(directed);
        foreach (var (u, v) in edges)
            g.AddEdge(u, v);
        return g;
    }

    [Fact]
    public void Section1Works()
    {
        var g = Build(true, ("a", "b"), ("a", "c"), ("b", "c"));
        Assert.Equal(2, Section1.InDegrees(g)["c"]);
        Assert.Equal(
            ["a", "b"],
            Section1.Reverse(g).Neighbors("c")
        );
    }

    [Fact]
    public void Section2Works()
    {
        var g = Build(false, (1, 2), (3, 4), (4, 5));
        g.AddVertex(6);
        Assert.Equal(3, Section2.CountComponents(g));
        Assert.False(Section2.HasCycle(g));
        Assert.True(
            Section2.HasCycle(
                Build(false, (1, 2), (2, 3), (3, 1))
            )
        );
        Assert.False(
            Section2.HasCycle(Build(false, (1, 0), (0, 2)))
        );
    }

    [Fact]
    public void Section3Works()
    {
        var courses = Build(
            true,
            ("Intro", "Programming I"),
            ("Programming I", "Programming II"),
            ("Calculus", "Programming II")
        );
        var order = Section3.TopologicalSort(courses);
        Assert.True(
            order.IndexOf("Intro")
                < order.IndexOf("Programming I")
        );
        Assert.True(
            order.IndexOf("Programming I")
                < order.IndexOf("Programming II")
        );
        Assert.Throws<InvalidOperationException>(() =>
            Section3.TopologicalSort(
                Build(true, ("a", "b"), ("b", "a"))
            )
        );
        Assert.True(
            Section3.IsBipartite(
                Build(false, (1, 2), (2, 3), (3, 4), (4, 1))
            )
        );
        Assert.False(
            Section3.IsBipartite(
                Build(false, (1, 2), (2, 3), (3, 1))
            )
        );
    }

    [Fact]
    public void Section4Works()
    {
        var g = new Graph<string>(directed: true);
        g.AddEdge("A", "B", 4);
        g.AddEdge("B", "C", 1);
        g.AddEdge("A", "C", 7);
        g.AddVertex("D");
        Assert.Equal(
            [0, 4, 5, double.PositiveInfinity],
            Section4.DijkstraMatrix(g.AdjacencyMatrix(), 0)
        );
        Assert.Equal(
            [0, 4, 2],
            Section4.BellmanFord(
                3,
                [(0, 1, 4), (1, 2, -2), (0, 2, 3)],
                0
            )
        );
        Assert.Throws<InvalidOperationException>(() =>
            Section4.BellmanFord(2, [(0, 1, 1), (1, 0, -2)], 0)
        );
    }

    [Fact]
    public void Section5Works()
    {
        var g = new Graph<string>();
        g.AddEdge("a", "b", 1);
        g.AddEdge("b", "c", 2);
        g.AddEdge("c", "d", 10);
        g.AddEdge("d", "e", 1);
        Assert.Equal(10, Section5.KruskalClusters(g, 2));
        Assert.Throws<InvalidOperationException>(() =>
            Section5.KruskalClusters(g, 1)
        );
        Assert.Equal(
            3,
            Section5.CountIslands([
                "##..#",
                "#..##",
                "..#..",
                ".....",
            ])
        );
    }

    [Fact]
    public void ChallengesWork()
    {
        string[] words =
        [
            "pasa",
            "masa",
            "mesa",
            "pata",
            "peso",
        ];
        Assert.Equal(
            3,
            Challenges.WordLadder("pala", "mesa", words)
        );
        Assert.Equal(
            -1,
            Challenges.WordLadder("pala", "nube", words)
        );
        Assert.Equal(
            1,
            Challenges.WordLadder("cana", "caña", ["caña"])
        );
        var dist = Challenges.FloydWarshall(
            new double[,]
            {
                { 0, 4, 7 },
                { Inf, 0, 1 },
                { Inf, Inf, 0 },
            }
        );
        Assert.Equal(5, dist[0, 2]);
        Assert.True(double.IsPositiveInfinity(dist[2, 0]));
        // weights of 0 and negative weights are real edges
        dist = Challenges.FloydWarshall(
            new double[,]
            {
                { 0, 0, Inf },
                { Inf, 0, -2 },
                { Inf, Inf, 0 },
            }
        );
        Assert.Equal(-2, dist[0, 2]);
        Assert.Equal(
            6,
            Challenges.KnightMoves(8, (0, 0), (7, 7))
        );
        Assert.Equal(
            -1,
            Challenges.KnightMoves(2, (0, 0), (1, 1))
        );
    }

    [Fact]
    public void KruskalClustersKeepsTheDecimals()
    {
        var g = new Graph<string>();
        g.AddEdge("A", "B", 1.5);
        g.AddEdge("B", "C", 2.7);
        Assert.Equal(2.7, Section5.KruskalClusters(g, 2));
    }
}
