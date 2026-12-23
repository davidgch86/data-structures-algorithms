// Usage snippets that appear in chapter 15 of the book.
using Dsa.Chapter15;

var roads = new Graph<string>();
foreach (
    var (u, v, km) in new[]
    {
        ("San José", "Heredia", 11),
        ("San José", "Alajuela", 20),
        ("San José", "Cartago", 25),
        ("Heredia", "Alajuela", 13),
        ("Alajuela", "Puntarenas", 75),
        ("San José", "Puntarenas", 100),
        ("San José", "Limón", 160),
        ("Cartago", "Limón", 140),
        ("Puntarenas", "Liberia", 135),
        ("Alajuela", "Liberia", 215),
    }
)
    roads.AddEdge(u, v, km);
Console.WriteLine(
    $"{roads.NumVertices} {roads.NumEdges} "
        + $"{roads.Degree("San José")}"
);
// 7 10 5

var small = new Graph<string>(directed: true);
small.AddEdge("A", "B", 4);
small.AddEdge("B", "C", 1);
small.AddEdge("A", "C", 7);
double[,] matrix = small.AdjacencyMatrix();
Console.WriteLine(
    $"{matrix[0, 1]} {matrix[0, 2]} {matrix[1, 2]} "
        + $"{matrix[2, 0]}"
);
// 4 7 1 0

Console.WriteLine(
    string.Join(", ", Traversal.Dfs(roads, "Cartago"))
);
// Cartago, San José, Heredia, Alajuela, Puntarenas, Liberia,
// Limón
Console.WriteLine(
    string.Join(", ", Traversal.Bfs(roads, "Cartago"))
);
// Cartago, San José, Limón, Heredia, Alajuela, Puntarenas,
// Liberia

var (distance, parent) = Paths.Dijkstra(roads, "San José");
var path = Paths.PathTo(parent, "San José", "Liberia");
Console.WriteLine(
    $"{distance["Liberia"]} {string.Join(", ", path)}"
);
// 230 San José, Alajuela, Puntarenas, Liberia

var tree = Spanning.Kruskal(roads);
Console.WriteLine(
    $"{tree.Count} {tree.Sum(edge => edge.Weight)}"
);
// 6 399
Console.WriteLine(
    Spanning.Prim(roads, "Limón").Sum(edge => edge.Weight)
);
// 399
