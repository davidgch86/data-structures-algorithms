"""Section 15.4: shortest paths."""

import math


def dijkstra_matrix(
    matrix: list[list[float]], source: int
) -> list[float]:
    """Dijkstra on an adjacency matrix (0 = no edge); scans for
    the closest vertex: O(V²).
    """
    n = len(matrix)
    distance = [math.inf] * n
    done = [False] * n
    distance[source] = 0
    for _ in range(n):
        u = min(
            (v for v in range(n) if not done[v]),
            key=lambda v: distance[v],
        )
        if distance[u] == math.inf:
            # the rest cannot be reached
            break
        done[u] = True
        for v in range(n):
            if (
                matrix[u][v] > 0
                and distance[u] + matrix[u][v] < distance[v]
            ):
                distance[v] = distance[u] + matrix[u][v]
    return distance


def bellman_ford(
    n: int, edges: list[tuple[int, int, float]], source: int
) -> list[float]:
    """Shortest paths that also work with negative weights:
    relax every edge n - 1 times.
    """
    distance = [math.inf] * n
    distance[source] = 0
    for _ in range(n - 1):
        for u, v, weight in edges:
            if distance[u] + weight < distance[v]:
                distance[v] = distance[u] + weight
    for u, v, weight in edges:
        if distance[u] + weight < distance[v]:
            raise ValueError("negative cycle")
    return distance
