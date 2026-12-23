"""A graph stored as adjacency lists, plus its adjacency
matrix."""

from collections.abc import Hashable


class Graph[V: Hashable]:
    """Vertices of any hashable type; edges with a weight;
    directed or undirected.
    """

    def __init__(self, directed: bool = False) -> None:
        self.directed = directed
        self._adjacent: dict[V, list[tuple[V, float]]] = {}
        self._edges: list[tuple[V, V, float]] = []

    def add_vertex(self, v: V) -> None:
        self._adjacent.setdefault(v, [])

    def add_edge(self, u: V, v: V, weight: float = 1.0) -> None:
        self.add_vertex(u)
        self.add_vertex(v)
        self._adjacent[u].append((v, weight))
        if not self.directed:
            # an undirected edge goes both ways
            self._adjacent[v].append((u, weight))
        self._edges.append((u, v, weight))

    def vertices(self) -> list[V]:
        return list(self._adjacent)

    def edges(self) -> list[tuple[V, V, float]]:
        return list(self._edges)

    def neighbors(self, v: V) -> list[V]:
        return [w for w, _ in self._adjacent[v]]

    def weighted_neighbors(self, v: V) -> list[tuple[V, float]]:
        return list(self._adjacent[v])

    def degree(self, v: V) -> int:
        """Edges leaving v (for an undirected graph, all the
        edges that touch v).
        """
        return len(self._adjacent[v])

    def num_vertices(self) -> int:
        return len(self._adjacent)

    def num_edges(self) -> int:
        return len(self._edges)


def adjacency_matrix[V: Hashable](
    graph: Graph[V],
) -> list[list[float]]:
    """matrix[i][j] is the weight of the edge from vertex i to
    vertex j, or 0 if there is none.
    """
    index = {v: i for i, v in enumerate(graph.vertices())}
    n = len(index)
    matrix = [[0.0] * n for _ in range(n)]
    for u in graph.vertices():
        for v, weight in graph.weighted_neighbors(u):
            matrix[index[u]][index[v]] = float(weight)
    return matrix
