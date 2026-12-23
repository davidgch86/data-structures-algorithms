"""Shortest paths with Dijkstra's algorithm."""

import heapq
import math
from collections.abc import Hashable
from itertools import count

from dsa.chapter15.graph import Graph


def dijkstra[V: Hashable](
    graph: Graph[V], source: V
) -> tuple[dict[V, float], dict[V, V | None]]:
    """Distance from source to every vertex, and the parent of
    each one on its shortest path.

    Weights must not be negative. O((V + E) log V) with a
    priority queue.
    """
    distance = {v: math.inf for v in graph.vertices()}
    parent: dict[V, V | None] = {
        v: None for v in graph.vertices()
    }
    seen: set[V] = set()
    distance[source] = 0
    # breaks ties so vertices are never compared
    tie = count()
    queue = [(0.0, next(tie), source)]
    while queue:
        # the closest vertex not yet finished
        _, _, u = heapq.heappop(queue)
        if u in seen:
            # an old, longer entry for u: skip it
            continue
        seen.add(u)
        for v, weight in graph.weighted_neighbors(u):
            if weight < 0:
                raise ValueError("negative weight")
            if (
                v not in seen
                and distance[u] + weight < distance[v]
            ):
                # relax: a shorter way to reach v
                distance[v] = distance[u] + weight
                parent[v] = u
                heapq.heappush(
                    queue, (distance[v], next(tie), v)
                )
    return distance, parent


def path_to[V: Hashable](
    parent: dict[V, V | None], source: V, target: V
) -> list[V]:
    """Walk the parents back from target, then reverse. An
    empty list means there is no path.
    """
    path = [target]
    while path[-1] != source:
        previous = parent.get(path[-1])
        if previous is None:
            # unreachable, or not in the graph
            return []
        path.append(previous)
    return path[::-1]
