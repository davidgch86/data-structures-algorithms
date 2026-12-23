"""Every snippet of chapter 15 that prints something."""

from dsa.chapter15.graph import Graph, adjacency_matrix
from dsa.chapter15.paths import dijkstra, path_to
from dsa.chapter15.spanning import kruskal, prim
from dsa.chapter15.traversal import bfs, dfs

roads: Graph[str] = Graph()
for u, v, km in [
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
]:
    roads.add_edge(u, v, km)
print(
    roads.num_vertices(),
    roads.num_edges(),
    roads.degree("San José"),
)
# 7 10 5

small: Graph[str] = Graph(directed=True)
small.add_edge("A", "B", 4)
small.add_edge("B", "C", 1)
small.add_edge("A", "C", 7)
print(adjacency_matrix(small))
# [[0.0, 4.0, 7.0], [0.0, 0.0, 1.0], [0.0, 0.0, 0.0]]

print(dfs(roads, "Cartago"))
# ['Cartago', 'San José', 'Heredia', 'Alajuela', 'Puntarenas',
#  'Liberia', 'Limón']
print(bfs(roads, "Cartago"))
# ['Cartago', 'San José', 'Limón', 'Heredia', 'Alajuela',
#  'Puntarenas', 'Liberia']

distance, parent = dijkstra(roads, "San José")
path = path_to(parent, "San José", "Liberia")
print(distance["Liberia"], path)
# 230 ['San José', 'Alajuela', 'Puntarenas', 'Liberia']

tree = kruskal(roads)
print(len(tree), sum(w for _, _, w in tree))
# 6 399
print(sum(w for _, _, w in prim(roads, "Limón")))
# 399
