import pytest

from dsa.chapter09 import (
    SinglyLinkedList,
    are_equal,
    josephus,
    merge_sorted,
    recursive_sum,
    remove_duplicates,
)


def test_are_equal():
    assert are_equal(
        SinglyLinkedList([1, 2]), SinglyLinkedList([1, 2])
    )
    assert not are_equal(
        SinglyLinkedList([1, 2]), SinglyLinkedList([2, 1])
    )
    assert not are_equal(
        SinglyLinkedList([1]), SinglyLinkedList([1, 2])
    )


def test_remove_duplicates():
    items = SinglyLinkedList([1, 3, 4, 5, 6, 7, 1])
    assert list(remove_duplicates(items)) == [1, 3, 4, 5, 6, 7]


def test_recursive_sum():
    assert recursive_sum(SinglyLinkedList([1, 2, 6]).head) == 9
    assert recursive_sum(None) == 0


def test_merge_sorted():
    a, b = (
        SinglyLinkedList([1, 2, 6]),
        SinglyLinkedList([3, 5, 6, 7]),
    )
    assert list(merge_sorted(a, b)) == [1, 2, 3, 5, 6, 6, 7]


@pytest.mark.parametrize(
    ("n", "k", "survivor"), [(7, 3, 4), (1, 5, 1), (5, 2, 3)]
)
def test_josephus(n, k, survivor):
    assert josephus(n, k) == survivor


def test_josephus_rejects_k_zero():
    with pytest.raises(ValueError):
        josephus(5, 0)
