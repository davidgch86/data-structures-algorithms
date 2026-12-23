import pytest

from dsa.chapter09 import (
    CircularLinkedList,
    DoublyLinkedList,
    Node,
    SinglyLinkedList,
)


# the "try it yourself" example in section 9.2
def test_nodes_by_hand():
    c = Node("fridge")
    b = Node("sofa", c)
    a = Node("door", b)
    assert a.next is not None and a.next.next is not None
    assert a.next.next.data == "fridge"


class TestSinglyLinkedList:
    def test_add_and_iterate(self):
        items = SinglyLinkedList[int]()
        items.add_last(2)
        items.add_first(1)
        items.add_last(3)
        assert list(items) == [1, 2, 3]
        assert len(items) == 3

    def test_insert_in_the_middle(self):
        items = SinglyLinkedList([1, 3])
        items.insert(1, 2)
        assert list(items) == [1, 2, 3]

    def test_remove_updates_tail(self):
        items = SinglyLinkedList([1, 2, 3])
        assert items.remove(3)
        items.add_last(4)
        assert list(items) == [1, 2, 4]
        assert not items.remove(99)

    def test_remove_last_until_empty(self):
        items = SinglyLinkedList([1, 2])
        assert items.remove_last() == 2
        assert items.remove_last() == 1
        assert items.is_empty()
        with pytest.raises(IndexError):
            items.remove_last()

    # the example in section 9.3
    def test_len_and_in_operator(self):
        pets = SinglyLinkedList(["pirate", "spotty"])
        assert len(pets) == 2
        assert "pirate" in pets
        assert pets.index_of("spotty") == 1
        assert "rex" not in pets

    def test_get_out_of_range(self):
        with pytest.raises(IndexError):
            SinglyLinkedList([1]).get(5)

    def test_repr(self):
        assert repr(SinglyLinkedList([7, 3])) == "[7 -> 3]"


class TestDoublyLinkedList:
    def test_both_directions(self):
        items = DoublyLinkedList([1, 2, 3])
        assert list(reversed(items)) == [3, 2, 1]

    def test_remove_ends_and_middle(self):
        items = DoublyLinkedList([1, 2, 3, 4])
        assert items.remove_last() == 4
        assert items.remove_first() == 1
        assert items.remove(2)
        assert list(items) == [3]
        assert list(reversed(items)) == [3]


class TestCircularLinkedList:
    def test_order_rotation_and_removal(self):
        circle = CircularLinkedList([1, 2, 3])
        circle.add_first(0)
        assert list(circle) == [0, 1, 2, 3]
        assert circle.remove_at(3) == 3
        assert list(circle) == [0, 1, 2]
        circle.rotate()
        assert list(circle) == [1, 2, 0]
