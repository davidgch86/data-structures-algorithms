import random

import pytest

from dsa.chapter13.solutions.challenges import (
    LRUCache,
    has_zero_sum_slice,
    longest_consecutive,
)
from dsa.chapter13.solutions.section1 import (
    find_all,
    sentinel_search,
)
from dsa.chapter13.solutions.section2 import (
    count_occurrences,
    integer_sqrt,
)
from dsa.chapter13.solutions.section3 import (
    bucket_counts,
    first_collision,
)
from dsa.chapter13.solutions.section4 import (
    two_sum,
    word_frequencies,
)
from dsa.chapter13.solutions.section5 import (
    RemovableProbingTable,
    average_probes,
)
from dsa.chapter13.solutions.section6 import (
    common_members,
    group_anagrams,
)


def test_section1():
    assert find_all([1, 2, 1, 3, 1], 1) == [0, 2, 4]
    items = [4, 8, 15]
    assert (
        sentinel_search(items, 8) == 1
        and sentinel_search(items, 9) == -1
    )
    assert items == [4, 8, 15]


def test_section2():
    assert count_occurrences([1, 3, 3, 3, 7], 3) == 3
    assert count_occurrences([1, 3, 7], 4) == 0
    assert [
        integer_sqrt(n) for n in [0, 1, 3, 4, 15, 16, 10**12]
    ] == [0, 1, 1, 2, 3, 4, 10**6]
    with pytest.raises(ValueError):
        integer_sqrt(-1)


def test_section3():
    assert (
        sum(bucket_counts(["Ana", "Luis", "Sofía", "Marta"], 8))
        == 4
    )
    assert (
        bucket_counts(["Ana", "Luis", "Sofía", "Marta"], 8)[3]
        == 2
    )
    assert first_collision(
        ["Ana", "Luis", "Sofía", "Marta"], 8
    ) == ("Luis", "Marta")
    assert first_collision(["Ana"], 8) is None


def test_section4():
    counts = word_frequencies("the cat and The dog")
    assert counts.get("the") == 2 and counts.get("dog") == 1
    assert two_sum([250, 400, 125, 600, 375], 1000) == (1, 3)
    assert two_sum([3, 3], 6) == (0, 1)
    assert two_sum([1, 2], 7) is None


def test_section5():
    rng = random.Random(4)
    table = RemovableProbingTable(8)
    model = {}
    for _ in range(3000):
        key = rng.randint(0, 60)
        if rng.random() < 0.4 and key in model:
            table.remove(key)
            del model[key]
        else:
            table.put(key, key * 2)
            model[key] = key * 2
        assert table.size() == len(model)
    for key in range(61):
        assert table.contains(key) == (key in model)
    with pytest.raises(KeyError):
        table.remove(1000)
    assert average_probes([0, 64, 128, 192], 64) == 1.5
    assert average_probes([], 8) == 0.0


def test_section6():
    groups = group_anagrams(
        ["roma", "amor", "mora", "sol", "los", "mar"]
    )
    assert sorted(map(sorted, groups)) == [
        ["amor", "mora", "roma"],
        ["los", "sol"],
        ["mar"],
    ]
    assert common_members(
        ["Ana", "Luis"], ["Luis", "Sofía"]
    ) == {"Luis"}


def test_challenges():
    cache = LRUCache(2)
    cache.put("a", "1")
    cache.put("b", "2")
    assert cache.get("a") == "1"
    # forgets b, the least recently used
    cache.put("c", "3")
    assert (
        cache.get("b") is None
        and cache.get("a") == "1"
        and cache.get("c") == "3"
    )
    assert (
        longest_consecutive([58, 12, 60, 11, 59, 13, 57, 30])
        == 4
    )
    assert longest_consecutive([]) == 0
    assert has_zero_sum_slice(
        [5, 3, -7, 4, 2]
    ) and not has_zero_sum_slice([1, 2, 3])


def test_lru_cache_rejects_zero_capacity():
    with pytest.raises(ValueError):
        LRUCache(0)
