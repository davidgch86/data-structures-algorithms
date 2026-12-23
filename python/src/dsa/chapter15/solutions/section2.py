"""Section 15.2: depth-first and breadth-first traversals."""

from collections.abc import Hashable

from dsa.chapter15.graph import Graph
from dsa.chapter15.traversal import bfs


def count_components[V: Hashable](graph: Graph[V]) -> int:
    """Pieces of an undirected graph: start a traversal from
    every vertex not seen yet.
    """
    seen: set[V] = set()
    pieces = 0
    for v in graph.vertices():
        if v not in seen:
            seen.update(bfs(graph, v))
            pieces += 1
    return pieces


def has_cycle[V: Hashable](graph: Graph[V]) -> bool:
    """An undirected graph has a cycle if DFS finds a visited
    vertex that is not the parent.
    """
    seen: set[V] = set()
    for start in graph.vertices():
        if start in seen:
            continue
        seen.add(start)
        stack: list[tuple[V, V | None]] = [(start, None)]
        while stack:
            u, parent = stack.pop()
            for v in graph.neighbors(u):
                if v == parent:
                    continue
                if v in seen:
                    return True
                seen.add(v)
                stack.append((v, u))
    return False
