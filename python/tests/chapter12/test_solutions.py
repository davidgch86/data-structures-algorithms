import random

import pytest

from dsa.chapter12.solutions.challenges import (
    RunningMedian,
    hybrid_quicksort,
    sort_nearly_sorted,
)
from dsa.chapter12.solutions.section1 import (
    is_h_sorted,
    shell_gaps,
    shell_sort_with_gaps,
)
from dsa.chapter12.solutions.section2 import (
    bottom_up_merge_sort,
    natural_runs,
)
from dsa.chapter12.solutions.section3 import (
    three_way_partition,
    three_way_quicksort,
)
from dsa.chapter12.solutions.section4 import (
    k_largest,
    merge_k_sorted,
)
from dsa.chapter12.solutions.section5 import (
    heap_sort_with_heap,
    is_max_heap,
)
from dsa.chapter12.solutions.section6 import (
    counting_sort,
    radix_sort_words,
)
from dsa.chapter12.solutions.section7 import (
    schedule,
    top_k_frequent,
)


def random_lists():
    rng = random.Random(9)
    return [
        [rng.randint(0, 20) for _ in range(n)]
        for n in [0, 1, 2, 7, 33, 100]
    ]


def test_section1():
    assert shell_gaps(20) == [10, 5, 2, 1]
    for data in random_lists():
        items = data.copy()
        shell_sort_with_gaps(items, shell_gaps(len(items)))
        assert items == sorted(data)
    items = [5, 4, 3, 2, 1, 0]
    shell_sort_with_gaps(items, [3, 1])
    assert is_h_sorted(items, 1) and is_h_sorted(
        [1, 0, 2, 1], 2
    )
    with pytest.raises(ValueError):
        shell_sort_with_gaps([1], [2])


def test_section2():
    for data in random_lists():
        items = data.copy()
        bottom_up_merge_sort(items)
        assert items == sorted(data)
    assert natural_runs([1, 2, 5, 3, 4, 0]) == [
        [1, 2, 5],
        [3, 4],
        [0],
    ]
    assert natural_runs([]) == []


def test_section3():
    items = [3, 1, 3, 5, 3, 0]
    lt, gt = three_way_partition(items, 3)
    assert (
        sorted(items[:lt]) == [0, 1]
        and items[lt:gt] == [3, 3, 3]
        and items[gt:] == [5]
    )
    for data in random_lists():
        items = data.copy()
        three_way_quicksort(items)
        assert items == sorted(data)


def test_section4():
    assert k_largest([4, 1, 9, 7, 3], 2) == [9, 7]
    assert k_largest([4, 1], 5) == [4, 1]
    assert k_largest([4], 0) == []
    assert merge_k_sorted([[1, 4, 9], [2, 3], [], [0, 10]]) == [
        0,
        1,
        2,
        3,
        4,
        9,
        10,
    ]


def test_section5():
    assert is_max_heap([9, 5, 8, 1, 2]) and not is_max_heap(
        [1, 5]
    )
    for data in random_lists():
        assert heap_sort_with_heap(data) == sorted(data)


def test_section6():
    assert counting_sort([3, 0, 2, 3, 1], 3) == [0, 1, 2, 3, 3]
    assert radix_sort_words(
        ["dab", "cab", "fad", "bad", "dad", "ebb", "ace"]
    ) == ["ace", "bad", "cab", "dab", "dad", "ebb", "fad"]
    with pytest.raises(ValueError):
        radix_sort_words(["ab", "abc"])


def test_section7():
    words = "the cat and the dog and the bird".split()
    assert top_k_frequent(words, 2) == ["the", "and"]
    assert schedule(
        [
            ("T1", 3),
            ("T2", 100),
            ("T3", 99),
            ("T4", 3),
            ("T5", 1000),
        ]
    ) == ["T5", "T2", "T3", "T1", "T4"]


def test_challenges():
    running = RunningMedian()
    medians = []
    for v in [5, 15, 1, 3, 8]:
        running.add(v)
        medians.append(running.median())
    assert medians == [5, 10, 5, 4, 5]
    with pytest.raises(IndexError):
        RunningMedian().median()
    assert sort_nearly_sorted([2, 1, 3, 5, 4, 6], 1) == [
        1,
        2,
        3,
        4,
        5,
        6,
    ]
    for data in random_lists():
        items = data.copy()
        hybrid_quicksort(items, cutoff=4)
        assert items == sorted(data)
    # exactly cutoff items, and no items with no cutoff
    items = [3, 1, 2]
    hybrid_quicksort(items, cutoff=3)
    assert items == [1, 2, 3]
    empty: list[int] = []
    hybrid_quicksort(empty, cutoff=0)
    assert empty == []


def test_section6_rejects_values_out_of_range():
    for items in ([-1, 2, 0], [0, 3]):
        with pytest.raises(ValueError):
            counting_sort(items, 2)
    for words in (["a_", "aa"], ["a1", "aa"], ["ñu", "aa"]):
        with pytest.raises(ValueError):
            radix_sort_words(words)


def test_is_h_sorted_rejects_h_zero():
    with pytest.raises(ValueError):
        is_h_sorted([1, 2, 3], 0)
