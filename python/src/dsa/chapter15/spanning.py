"""Minimum spanning trees: Kruskal with a disjoint set, and Prim
with a priority queue.
"""

import heapq
from collections.abc import Hashable
from itertools import count

from dsa.chapter15.graph import Graph


class DisjointSet[V: Hashable]:
    """Union-find: which group is each item in? Groups only ever
    merge.
    """

    def __init__(self, items: list[V]) -> None:
        # every item starts as its own group
        self._parent = {item: item for item in items}
        self._size = dict.fromkeys(items, 1)

    def find(self, item: V) -> V:
        """The representative of item's group, flattening the
        path on the way (path compression).
        """
        root = item
        while self._parent[root] != root:
            root = self._parent[root]
        while self._parent[item] != root:
            self._parent[item], item = root, self._parent[item]
        return root

    def union(self, a: V, b: V) -> bool:
        """Merge the groups of a and b. False if they were
        already together.
        """
        ra, rb = self.find(a), self.find(b)
        if ra == rb:
            return False
        if self._size[ra] < self._size[rb]:
            ra, rb = rb, ra
        # the smaller group hangs from the larger
        self._parent[rb] = ra
        self._size[ra] += self._size[rb]
        return True


def kruskal[V: Hashable](
    graph: Graph[V],
) -> list[tuple[V, V, float]]:
    """Take the cheapest edges first, skipping any edge that
    would close a cycle.
    """
    groups = DisjointSet(graph.vertices())
    tree = []
    for u, v, weight in sorted(
        graph.edges(), key=lambda edge: edge[2]
    ):
        # u and v were in different groups
        if groups.union(u, v):
            tree.append((u, v, weight))
    return tree


def prim[V: Hashable](
    graph: Graph[V], start: V
) -> list[tuple[V, V, float]]:
    """Grow one tree from start, always adding the cheapest edge
    that reaches a new vertex.
    """
    in_tree = {start}
    tree = []
    tie = count()
    queue = [
        (w, next(tie), start, v)
        for v, w in graph.weighted_neighbors(start)
    ]
    heapq.heapify(queue)
    while queue and len(in_tree) < graph.num_vertices():
        weight, _, u, v = heapq.heappop(queue)
        if v in in_tree:
            continue
        in_tree.add(v)
        tree.append((u, v, weight))
        for w, cost in graph.weighted_neighbors(v):
            if w not in in_tree:
                heapq.heappush(queue, (cost, next(tie), v, w))
    return tree
