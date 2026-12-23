import math
import random

import pytest

from dsa.chapter15.graph import Graph
from dsa.chapter15.paths import dijkstra, path_to
from dsa.chapter15.solutions.challenges import floyd_warshall
from dsa.chapter15.spanning import DisjointSet, kruskal, prim
from dsa.chapter15.traversal import bfs, dfs


def random_graph(seed, n=30, m=80):
    rng = random.Random(seed)
    g = Graph()
    for v in range(n):
        g.add_vertex(v)
    for _ in range(m):
        u, v = rng.sample(range(n), 2)
        g.add_edge(u, v, rng.randint(1, 50))
    return g


def test_traversals_visit_each_reachable_vertex_once():
    g = random_graph(1)
    for order in (dfs(g, 0), bfs(g, 0)):
        assert len(order) == len(set(order)) and order[0] == 0
    assert set(dfs(g, 0)) == set(bfs(g, 0))


def test_dijkstra_matches_floyd_warshall():
    for seed in range(5):
        g = random_graph(seed, n=15, m=30)
        matrix = [
            [0.0 if i == j else math.inf for j in range(15)]
            for i in range(15)
        ]
        # keep the cheapest parallel edge
        for u, v, w in g.edges():
            for a, b in ((u, v), (v, u)):
                matrix[a][b] = min(matrix[a][b], w)
        all_pairs = floyd_warshall(matrix)
        distance, parent = dijkstra(g, 0)
        for v in range(15):
            assert distance[v] == all_pairs[0][v]
            if distance[v] < math.inf:
                path = path_to(parent, 0, v)
                assert path[0] == 0 and path[-1] == v


def test_kruskal_and_prim_agree():
    for seed in range(5):
        g = random_graph(seed)
        k, p = kruskal(g), prim(g, 0)
        # connected
        if len(k) == g.num_vertices() - 1:
            assert sum(w for *_, w in k) == sum(
                w for *_, w in p
            )
            assert len(p) == len(k)


def test_disjoint_set():
    ds = DisjointSet(list(range(6)))
    assert ds.union(0, 1) and ds.union(2, 3) and ds.union(1, 3)
    assert not ds.union(0, 2)
    assert ds.find(0) == ds.find(3) and ds.find(4) != ds.find(5)


def test_directed_graph_only_goes_one_way():
    g = Graph(directed=True)
    g.add_edge("a", "b")
    assert g.neighbors("a") == ["b"] and g.neighbors("b") == []
    assert dfs(g, "b") == ["b"]


def test_path_to_tells_unreachable_from_the_source():
    g = Graph(directed=True)
    g.add_edge("a", "b")
    g.add_vertex("c")
    _, parent = dijkstra(g, "a")
    assert path_to(parent, "a", "b") == ["a", "b"]
    assert path_to(parent, "a", "a") == ["a"]
    # c is in the graph but has no way in; z isn't in it
    assert path_to(parent, "a", "c") == []
    assert path_to(parent, "a", "z") == []


def test_dijkstra_rejects_negative_weight():
    g = Graph()
    g.add_edge("a", "b", -1)
    with pytest.raises(ValueError):
        dijkstra(g, "a")
