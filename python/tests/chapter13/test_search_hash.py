import bisect
import random

import pytest

from dsa.chapter13.hashing import (
    HashTable,
    LinearProbingTable,
    polynomial_hash,
)
from dsa.chapter13.searching import (
    binary_search,
    linear_search,
    lower_bound,
)


def test_searches_agree_with_python():
    rng = random.Random(13)
    for n in [0, 1, 2, 9, 100]:
        items = sorted(rng.randint(0, 50) for _ in range(n))
        for target in range(-1, 52):
            i = binary_search(items, target)
            assert (i == -1 and target not in items) or items[
                i
            ] == target
            assert lower_bound(
                items, target
            ) == bisect.bisect_left(items, target)
            j = linear_search(items, target)
            assert j == (
                items.index(target) if target in items else -1
            )


def test_polynomial_hash_matches_formula():
    assert polynomial_hash("ab", 10**9) == 97 * 31 + 98
    assert 0 <= polynomial_hash("anything", 7) < 7


@pytest.mark.parametrize("cls", [HashTable, LinearProbingTable])
def test_tables_against_dict(cls):
    rng = random.Random(1)
    table = cls()
    model = {}
    for _ in range(2000):
        key = rng.randint(0, 300)
        value = rng.random()
        table.put(key, value)
        model[key] = value
    assert table.size() == len(model)
    for key in range(-5, 310):
        assert table.contains(key) == (key in model)
        if key in model:
            assert table.get(key) == model[key]
        else:
            with pytest.raises(KeyError):
                table.get(key)


def test_chaining_remove_and_resize():
    table = HashTable(2)
    for word in "one two three four five six".split():
        table.put(word, len(word))
    assert table.load_factor() <= 0.75
    assert sorted(table.keys()) == sorted(
        "one two three four five six".split()
    )
    table.remove("two")
    assert not table.contains("two") and table.size() == 5
    with pytest.raises(KeyError):
        table.remove("two")
