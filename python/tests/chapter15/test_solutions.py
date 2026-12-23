import math

import pytest

from dsa.chapter15.graph import Graph, adjacency_matrix
from dsa.chapter15.solutions.challenges import (
    floyd_warshall,
    knight_moves,
    word_ladder,
)
from dsa.chapter15.solutions.section1 import in_degrees, reverse
from dsa.chapter15.solutions.section2 import (
    count_components,
    has_cycle,
)
from dsa.chapter15.solutions.section3 import (
    is_bipartite,
    topological_sort,
)
from dsa.chapter15.solutions.section4 import (
    bellman_ford,
    dijkstra_matrix,
)
from dsa.chapter15.solutions.section5 import (
    count_islands,
    kruskal_clusters,
)


def undirected(*edges):
    g = Graph()
    for e in edges:
        g.add_edge(*e)
    return g


def directed(*edges):
    g = Graph(directed=True)
    for e in edges:
        g.add_edge(*e)
    return g


def test_section1():
    g = directed(("a", "b"), ("a", "c"), ("b", "c"))
    assert in_degrees(g) == {"a": 0, "b": 1, "c": 2}
    assert reverse(g).neighbors("c") == ["a", "b"]


def test_section2():
    g = undirected((1, 2), (3, 4), (4, 5))
    g.add_vertex(6)
    assert count_components(g) == 3
    assert not has_cycle(g)
    assert has_cycle(undirected((1, 2), (2, 3), (3, 1)))


def test_section3():
    courses = directed(
        ("Intro", "Programming I"),
        ("Programming I", "Programming II"),
        ("Calculus", "Programming II"),
    )
    order = topological_sort(courses)
    assert (
        order.index("Intro")
        < order.index("Programming I")
        < order.index("Programming II")
    )
    assert order.index("Calculus") < order.index(
        "Programming II"
    )
    with pytest.raises(ValueError):
        topological_sort(directed(("a", "b"), ("b", "a")))
    assert is_bipartite(
        undirected((1, 2), (2, 3), (3, 4), (4, 1))
    )
    assert not is_bipartite(undirected((1, 2), (2, 3), (3, 1)))


def test_section4():
    g = directed(("A", "B", 4), ("B", "C", 1), ("A", "C", 7))
    g.add_vertex("D")
    assert dijkstra_matrix(adjacency_matrix(g), 0) == [
        0,
        4,
        5,
        math.inf,
    ]
    assert bellman_ford(
        3, [(0, 1, 4), (1, 2, -2), (0, 2, 3)], 0
    ) == [0, 4, 2]
    with pytest.raises(ValueError):
        bellman_ford(2, [(0, 1, 1), (1, 0, -2)], 0)


def test_section5():
    g = undirected(
        ("a", "b", 1),
        ("b", "c", 2),
        ("c", "d", 10),
        ("d", "e", 1),
    )
    assert kruskal_clusters(g, 2) == 10
    with pytest.raises(ValueError):
        kruskal_clusters(g, 1)
    assert (
        count_islands(["##..#", "#..##", "..#..", "....."]) == 3
    )
    assert count_islands([]) == 0


def test_challenges():
    words = ["pasa", "masa", "mesa", "pata", "peso"]
    assert word_ladder("pala", "mesa", words) == 3
    assert word_ladder("pala", "nube", words) == -1
    assert word_ladder("cana", "caña", ["caña"]) == 1
    inf = math.inf
    dist = floyd_warshall(
        [[0, 4, 7], [inf, 0, 1], [inf, inf, 0]]
    )
    assert dist[0][2] == 5 and dist[2][0] == inf
    # a weight of 0 is a real edge, and so is a negative one
    dist = floyd_warshall(
        [[0, 0, inf], [inf, 0, -2], [inf, inf, 0]]
    )
    assert dist[0][2] == -2
    assert knight_moves(8, (0, 0), (7, 7)) == 6
    assert knight_moves(8, (0, 0), (0, 0)) == 0
    assert knight_moves(2, (0, 0), (1, 1)) == -1


def test_kruskal_clusters_keeps_the_decimals():
    g = Graph()
    g.add_edge("A", "B", 1.5)
    g.add_edge("B", "C", 2.7)
    assert kruskal_clusters(g, 2) == 2.7
