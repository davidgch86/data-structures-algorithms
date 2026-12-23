"""Depth-first and breadth-first traversals."""

from collections import deque
from collections.abc import Hashable

from dsa.chapter15.graph import Graph


def dfs[V: Hashable](graph: Graph[V], start: V) -> list[V]:
    """Go as deep as possible along each path before backing up
    (like pre-order in a tree).
    """
    visited: set[V] = set()
    order: list[V] = []

    def visit(u: V) -> None:
        visited.add(u)
        order.append(u)
        for v in graph.neighbors(u):
            if v not in visited:
                visit(v)

    visit(start)
    return order


def bfs[V: Hashable](graph: Graph[V], start: V) -> list[V]:
    """Visit all neighbors first, then their neighbors (like
    level order in a tree).
    """
    visited = {start}
    order = []
    pending = deque([start])
    while pending:
        u = pending.popleft()
        order.append(u)
        for v in graph.neighbors(u):
            if v not in visited:
                # mark when queued, so nobody queues it twice
                visited.add(v)
                pending.append(v)
    return order
