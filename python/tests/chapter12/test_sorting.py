import random

import pytest

from dsa.chapter12.efficient import (
    heap_sort,
    merge_sort,
    quicksort,
    shell_sort,
)
from dsa.chapter12.heap import BinaryHeap, HeapJobQueue
from dsa.chapter12.radix import radix_sort

SORTS = [shell_sort, merge_sort, quicksort, heap_sort]


@pytest.mark.parametrize("sort", SORTS)
def test_sorts(sort):
    rng = random.Random(12)
    for n in [0, 1, 2, 3, 10, 100, 257]:
        for data in (
            [rng.randint(0, 9) for _ in range(n)],
            list(range(n)),
            list(range(n, 0, -1)),
        ):
            items = data.copy()
            sort(items)
            assert items == sorted(data)


def test_merge_sort_is_stable_and_n_log_n():
    class Card:
        def __init__(self, rank, suit):
            self.rank, self.suit = rank, suit

        def __lt__(self, other):
            return self.rank < other.rank

    cards = [
        Card(2, "a"),
        Card(1, "b"),
        Card(2, "c"),
        Card(1, "d"),
    ]
    merge_sort(cards)
    assert [c.suit for c in cards] == ["b", "d", "a", "c"]
    assert (
        merge_sort(list(range(1024, 0, -1))).comparisons
        <= 1024 * 10
    )


def test_quicksort_on_sorted_input_is_not_quadratic():
    assert quicksort(list(range(2000))).comparisons < 2000 * 15


def test_heap_against_sorted():
    rng = random.Random(3)
    heap = BinaryHeap()
    values = [rng.randint(-50, 50) for _ in range(300)]
    for v in values:
        heap.push(v)
    assert heap.peek() == min(values)
    assert [heap.pop() for _ in range(heap.size())] == sorted(
        values
    )
    with pytest.raises(IndexError):
        heap.pop()
    with pytest.raises(IndexError):
        heap.peek()


def test_heap_job_queue_keeps_arrival_order_on_ties():
    jobs = HeapJobQueue()
    for i in range(10):
        jobs.enqueue(f"J{i}", 1)
    assert [jobs.dequeue() for _ in range(10)] == [
        f"J{i}" for i in range(10)
    ]
    assert jobs.is_empty()


def test_radix():
    rng = random.Random(5)
    data = [rng.randint(0, 99_999) for _ in range(500)]
    items = data.copy()
    assert radix_sort(items) == 5
    assert items == sorted(data)
    zeros = [0, 0]
    assert radix_sort(zeros) == 0 and zeros == [0, 0]
    with pytest.raises(ValueError):
        radix_sort([3, -1])


@pytest.mark.parametrize("different", [1, 3])
def test_quicksort_survives_many_repeated_values(different):
    items = [i % different for i in range(3000)]
    expected = sorted(items)
    quicksort(items)
    assert items == expected
