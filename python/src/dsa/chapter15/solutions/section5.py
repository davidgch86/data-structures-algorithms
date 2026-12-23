"""Section 15.5: minimum spanning trees."""

from collections.abc import Hashable

from dsa.chapter15.graph import Graph
from dsa.chapter15.spanning import DisjointSet


def kruskal_clusters[V: Hashable](
    graph: Graph[V], k: int
) -> float:
    """Run Kruskal but stop at k groups; returns the cheapest
    edge between two groups.
    """
    groups = DisjointSet(graph.vertices())
    pieces = graph.num_vertices()
    for u, v, weight in sorted(
        graph.edges(), key=lambda edge: edge[2]
    ):
        if groups.find(u) == groups.find(v):
            continue
        if pieces == k:
            # the first edge we refuse to add
            return weight
        groups.union(u, v)
        pieces -= 1
    raise ValueError("not enough edges to keep k groups apart")


def count_islands(grid: list[str]) -> int:
    """Groups of '#' cells that touch up, down, left or right,
    with a disjoint set.
    """
    land = [
        (r, c)
        for r, row in enumerate(grid)
        for c, ch in enumerate(row)
        if ch == "#"
    ]
    groups = DisjointSet(land)
    islands = len(land)
    for r, c in land:
        for nr, nc in ((r + 1, c), (r, c + 1)):
            if (
                nr < len(grid)
                and nc < len(grid[nr])
                and grid[nr][nc] == "#"
            ):
                if groups.union((r, c), (nr, nc)):
                    islands -= 1
    return islands
