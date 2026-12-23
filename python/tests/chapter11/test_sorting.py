import random

import pytest

from dsa.chapter11.measure import SORTS, compare_sorts


@pytest.mark.parametrize("name", SORTS)
def test_every_method_sorts(name):
    rng = random.Random(11)
    sort = SORTS[name]
    for n in [0, 1, 2, 3, 10, 57]:
        data = [rng.randint(0, 20) for _ in range(n)]
        items = data.copy()
        sort(items)
        assert items == sorted(data)
    words = ["pear", "apple", "fig"]
    sort(words)
    assert words == ["apple", "fig", "pear"]


@pytest.mark.parametrize(
    "name",
    [
        "bubble",
        "improved bubble",
        "sinking",
        "insertion",
        "counting selection",
    ],
)
def test_stable_methods_keep_ties_in_order(name):
    class Card:
        def __init__(self, rank, suit):
            self.rank, self.suit = rank, suit

        def __lt__(self, other):
            return self.rank < other.rank

    cards = [
        Card(3, "a"),
        Card(1, "b"),
        Card(3, "c"),
        Card(1, "d"),
    ]
    SORTS[name](cards)
    assert [c.suit for c in cards] == ["b", "d", "a", "c"]


def test_selection_is_not_stable():
    class Card:
        def __init__(self, rank, suit):
            self.rank, self.suit = rank, suit

        def __lt__(self, other):
            return self.rank < other.rank

    cards = [Card(2, "a"), Card(2, "b"), Card(1, "c")]
    SORTS["selection"](cards)
    assert [c.suit for c in cards] == ["c", "b", "a"]


def test_compare_sorts_measures_time():
    rows = compare_sorts(list(range(50, 0, -1)))
    assert len(rows) == len(SORTS)
    assert all(row.seconds >= 0 for row in rows)
