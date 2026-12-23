"""Section 15.3: applications of traversals."""

from collections import deque
from collections.abc import Hashable

from dsa.chapter15.graph import Graph
from dsa.chapter15.solutions.section1 import in_degrees


def topological_sort[V: Hashable](graph: Graph[V]) -> list[V]:
    """Kahn's algorithm: repeatedly take a vertex with no edges
    arriving. Fails on a cycle.
    """
    remaining = in_degrees(graph)
    ready = deque(
        v for v in graph.vertices() if remaining[v] == 0
    )
    order = []
    while ready:
        u = ready.popleft()
        order.append(u)
        for v in graph.neighbors(u):
            remaining[v] -= 1
            if remaining[v] == 0:
                ready.append(v)
    if len(order) < graph.num_vertices():
        raise ValueError("the graph has a cycle")
    return order


def is_bipartite[V: Hashable](graph: Graph[V]) -> bool:
    """Can the vertices be painted with two colors so no edge
    joins two of the same color?
    """
    color: dict[V, int] = {}
    for start in graph.vertices():
        if start in color:
            continue
        color[start] = 0
        pending = deque([start])
        while pending:
            u = pending.popleft()
            for v in graph.neighbors(u):
                if v not in color:
                    color[v] = 1 - color[u]
                    pending.append(v)
                elif color[v] == color[u]:
                    return False
    return True
