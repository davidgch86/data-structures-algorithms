import pytest

from dsa.chapter09 import (
    DoublyLinkedList,
    Node,
    SinglyLinkedList,
)
from dsa.chapter09.solutions.challenges import (
    Pet,
    find_by_name,
    has_cycle,
    position_of_owner,
    run_menu,
    sorted_by_id,
)
from dsa.chapter09.solutions.section2 import (
    build_chain,
    chain_length,
    chain_to_string,
)
from dsa.chapter09.solutions.section3 import (
    middle,
    remove_all,
    reverse,
    sublist,
)
from dsa.chapter09.solutions.section4 import (
    BrowserHistory,
    SentinelDoublyLinkedList,
    is_palindrome,
)
from dsa.chapter09.solutions.section5 import (
    CircularDoublyLinkedList,
    elimination_order,
    round_robin,
)
from dsa.chapter09.solutions.section6 import (
    measure_front_insertions,
)


class TestSection2:
    def test_build_and_measure_chain(self):
        head = build_chain(["a", "b", "c"])
        assert chain_length(head) == 3
        assert chain_to_string(head) == "a -> b -> c"

    def test_empty_chain(self):
        assert build_chain([]) is None
        assert chain_length(None) == 0
        assert chain_to_string(None) == "(empty)"


class TestSection3:
    def test_reverse(self):
        items = SinglyLinkedList([1, 2, 3])
        reverse(items)
        assert list(items) == [3, 2, 1]
        items.add_last(0)  # the tail must be updated too
        assert list(items) == [3, 2, 1, 0]

    def test_reverse_empty(self):
        items = SinglyLinkedList[int]()
        reverse(items)
        assert list(items) == []

    def test_sublist(self):
        assert list(
            sublist(SinglyLinkedList("abcde"), 1, 4)
        ) == ["b", "c", "d"]
        with pytest.raises(IndexError):
            sublist(SinglyLinkedList([1]), 0, 5)

    def test_remove_all(self):
        items = SinglyLinkedList([1, 2, 1, 3, 1])
        assert remove_all(items, 1) == 3
        assert list(items) == [2, 3]

    @pytest.mark.parametrize(
        ("values", "expected"),
        [([1], 1), ([1, 2, 3], 2), ([1, 2, 3, 4], 3)],
    )
    def test_middle(self, values, expected):
        assert middle(SinglyLinkedList(values)) == expected


class TestSection4:
    def test_browser_history(self):
        history = BrowserHistory("home")
        history.visit("news")
        history.visit("sports")
        assert history.back() == "news"
        assert history.back() == "home"
        assert history.back() == "home"  # nothing further back
        assert history.forward() == "news"
        history.visit("weather")  # drops "sports"
        assert history.forward() == "weather"
        assert history.current == "weather"

    def test_sentinel_list(self):
        items = SentinelDoublyLinkedList([2, 3])
        items.add_first(1)
        assert list(items) == [1, 2, 3]
        assert items.remove_last() == 3
        assert items.remove_first() == 1
        assert list(items) == [2]
        assert len(items) == 1
        items.remove_first()
        with pytest.raises(IndexError):
            items.remove_first()

    @pytest.mark.parametrize(
        ("word", "expected"),
        [
            ("oso", True),
            ("anna", True),
            ("sol", False),
            ("", True),
        ],
    )
    def test_is_palindrome(self, word, expected):
        assert is_palindrome(DoublyLinkedList(word)) is expected


class TestSection5:
    def test_elimination_order(self):
        assert elimination_order(9, 4) == [
            4,
            8,
            3,
            9,
            6,
            5,
            7,
            2,
            1,
        ]

    def test_round_robin(self):
        tasks = {"A": 5, "B": 2, "C": 4}
        assert round_robin(tasks, 2) == ["B", "C", "A"]

    def test_circular_doubly(self):
        items = CircularDoublyLinkedList([2, 3])
        items.insert_first(1)
        items.insert_last(4)
        assert list(items) == [1, 2, 3, 4]
        assert list(reversed(items)) == [4, 3, 2, 1]
        assert items.remove_at(0) == 1
        assert items.remove_at(2) == 4
        assert list(items) == [2, 3]
        assert str(items) == "2 <-> 3 <-> (back to start)"


class TestSection6:
    def test_measure_returns_times(self):
        list_time, deque_time = measure_front_insertions(1_000)
        assert list_time >= 0 and deque_time >= 0


class TestChallenges:
    @pytest.fixture
    def pets(self):
        return SinglyLinkedList(
            [
                Pet(3, "Pirate", "dog", "Carlos"),
                Pet(1, "Spotty", "cat", "Leticia"),
                Pet(2, "Rex", "dog", "Ana"),
            ]
        )

    def test_pet_queries(self, pets):
        assert find_by_name(pets, "Pirate") is not None
        assert find_by_name(pets, "Bobby") is None
        assert position_of_owner(pets, "Leticia") == 1

    def test_pets_sorted(self, pets):
        assert [p.id for p in sorted_by_id(pets)] == [1, 2, 3]
        assert [
            p.id for p in sorted_by_id(pets, descending=True)
        ] == [3, 2, 1]

    def test_has_cycle(self):
        c = Node(3)
        b = Node(2, c)
        a = Node(1, b)
        assert not has_cycle(a)
        c.next = a
        assert has_cycle(a)
        assert not has_cycle(None)

    def test_menu(self):
        answers = iter(
            [
                "1",
                "apple",
                "1",
                "pear",
                "4",
                "2",
                "pear",
                "3",
                "apple",
                "5",
                "9",
                "0",
            ]
        )
        output: list[str] = []
        run_menu(lambda _prompt: next(answers), output.append)
        assert "Count: 2" in output
        assert "Position: 1" in output
        assert "Removed" in output
        assert "['pear']" in output
        assert "Invalid option" in output
        assert output[-1] == "Bye!"


def test_round_robin_rejects_zero_quantum():
    with pytest.raises(ValueError):
        round_robin({"a": 3}, 0)
