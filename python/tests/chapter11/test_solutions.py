import random

import pytest

from dsa.chapter11.elementary import (
    improved_bubble_sort,
    sinking_sort,
)
from dsa.chapter11.solutions.challenges import (
    gnome_sort,
    min_swaps_to_sort,
    odd_even_sort,
)
from dsa.chapter11.solutions.section1 import (
    count_inversions,
    is_sorted,
)
from dsa.chapter11.solutions.section2 import (
    cocktail_sort,
    sinking_sort_descending,
)
from dsa.chapter11.solutions.section3 import ranks, smallest_k
from dsa.chapter11.solutions.section4 import (
    binary_insertion_sort,
    insert_sorted,
)
from dsa.chapter11.solutions.section5 import (
    best_and_worst,
    fewest_moves,
)
from dsa.chapter11.solutions.section6 import (
    Student,
    by_grade_keeping_order,
    by_grade_then_name,
)


def random_lists():
    rng = random.Random(7)
    return [
        [rng.randint(0, 30) for _ in range(n)]
        for n in [0, 1, 2, 5, 20, 40]
    ]


def test_section1():
    assert (
        is_sorted([])
        and is_sorted([1, 1, 2])
        and not is_sorted([2, 1])
    )
    assert count_inversions([1, 2, 3]) == 0
    assert count_inversions([3, 2, 1]) == 3
    assert count_inversions([2, 4, 1, 3]) == 3
    for data in random_lists():
        assert (
            count_inversions(data)
            == sinking_sort(data.copy()).moves
        )


def test_section2():
    for data in random_lists():
        down = data.copy()
        sinking_sort_descending(down)
        assert down == sorted(data, reverse=True)
        items = data.copy()
        stats = cocktail_sort(items)
        assert items == sorted(data)
        assert stats.moves == count_inversions(data)
    turtle = [7, 1, 2, 3, 4, 5, 6]
    assert (
        cocktail_sort(turtle.copy()).comparisons
        < improved_bubble_sort(turtle).comparisons
    )


def test_section3():
    assert smallest_k([9, 3, 7, 1, 5], 2) == [1, 3]
    assert smallest_k([4, 2], 5) == [2, 4]
    assert ranks([70, 95, 60, 95]) == [3, 1, 4, 1]


def test_section4():
    items = [1, 3, 5]
    insert_sorted(items, 4)
    insert_sorted(items, 0)
    insert_sorted(items, 9)
    assert items == [0, 1, 3, 4, 5, 9]
    for data in random_lists():
        items = data.copy()
        binary_insertion_sort(items)
        assert items == sorted(data)
    assert (
        binary_insertion_sort(list(range(1024, 0, -1)))
        < 11 * 1024
    )


def test_section5():
    from dsa.chapter11.measure import SORTS

    assert best_and_worst(SORTS["insertion"], 10) == (9, 45)
    assert best_and_worst(SORTS["selection"], 10) == (45, 45)
    assert fewest_moves(200, 1) == "counting selection"


def test_section6():
    students = [
        Student("Luis", 80),
        Student("Ana", 95),
        Student("Bea", 80),
        Student("Abel", 80),
    ]
    assert [s.name for s in by_grade_then_name(students)] == [
        "Ana",
        "Abel",
        "Bea",
        "Luis",
    ]
    assert [
        s.name for s in by_grade_keeping_order(students)
    ] == ["Ana", "Luis", "Bea", "Abel"]


def test_challenges():
    for data in random_lists():
        a, b = data.copy(), data.copy()
        gnome_sort(a)
        odd_even_sort(b)
        assert a == b == sorted(data)
    assert min_swaps_to_sort([1, 2, 3]) == 0
    assert min_swaps_to_sort([2, 1, 3]) == 1
    assert min_swaps_to_sort([4, 3, 2, 1]) == 2
    assert min_swaps_to_sort([2, 3, 4, 1]) == 3


def test_smallest_k_rejects_negative_k():
    with pytest.raises(ValueError):
        smallest_k([3, 1, 2], -1)


def test_min_swaps_to_sort_rejects_repeats():
    with pytest.raises(ValueError):
        min_swaps_to_sort([2, 1, 2])
