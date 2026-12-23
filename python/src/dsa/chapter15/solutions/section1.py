"""Section 15.1: what a graph is and how to store it."""

from collections.abc import Hashable

from dsa.chapter15.graph import Graph


def in_degrees[V: Hashable](graph: Graph[V]) -> dict[V, int]:
    """How many edges arrive at each vertex of a directed
    graph."""
    result = dict.fromkeys(graph.vertices(), 0)
    for _, v, _ in graph.edges():
        result[v] += 1
    return result


def reverse[V: Hashable](graph: Graph[V]) -> Graph[V]:
    """The same directed graph with every edge pointing the
    other way.
    """
    result: Graph[V] = Graph(directed=True)
    for v in graph.vertices():
        result.add_vertex(v)
    for u, v, weight in graph.edges():
        result.add_edge(v, u, weight)
    return result
