import pytest

from dsa.chapter10.applications import evaluate_postfix
from dsa.chapter10.queues import Job
from dsa.chapter10.solutions.challenges import (
    MinStack,
    QueueWithTwoStacks,
    mirror_stack,
)
from dsa.chapter10.solutions.section1 import (
    reverse_text,
    to_binary,
)
from dsa.chapter10.solutions.section2 import (
    TextEditor,
    infix_to_postfix,
)
from dsa.chapter10.solutions.section3 import (
    matching_from_top,
    reverse_stack,
)
from dsa.chapter10.solutions.section4 import (
    RecentMessages,
    hot_potato,
)
from dsa.chapter10.solutions.section5 import (
    LowestFirstQueue,
    process_in_order,
)
from dsa.chapter10.solutions.section6 import shortest_route
from dsa.chapter10.stacks import LinkedStack


def stack_of(values):
    """Build a stack whose TOP is values[0]."""
    stack = LinkedStack()
    for value in reversed(values):
        stack.push(value)
    return stack


def contents(stack):
    items = []
    while not stack.is_empty():
        items.append(stack.pop())
    return items


def test_section1():
    assert reverse_text("stack") == "kcats"
    assert [to_binary(n) for n in (0, 1, 5, 10)] == [
        "0",
        "1",
        "101",
        "1010",
    ]


def test_infix_to_postfix_and_back():
    assert infix_to_postfix("3 + 4 * 2") == "3 4 2 * +"
    assert infix_to_postfix("( 3 + 4 ) * 2") == "3 4 + 2 *"
    assert infix_to_postfix("8 - 3 - 2") == "8 3 - 2 -"
    assert (
        evaluate_postfix(
            infix_to_postfix("( 1 + 2 ) * ( 3 + 4 ) / 7")
        )
        == 3
    )


def test_text_editor():
    editor = TextEditor()
    editor.type("Hello")
    editor.type(" world")
    editor.undo()
    assert editor.text == "Hello"
    editor.redo()
    assert editor.text == "Hello world"
    editor.undo()
    editor.type("!")
    editor.redo()
    assert editor.text == "Hello!"


def test_matching_from_top():
    a = stack_of(["green", "blue", "red", "white"])
    b = stack_of(["green", "blue", "white"])
    assert (
        matching_from_top(a, b) == matching_from_top(b, a) == 2
    )
    assert matching_from_top(LinkedStack(), b) == 0
    assert matching_from_top(stack_of(["red"]), b) == 0
    assert (
        matching_from_top(
            a, stack_of(["green", "blue", "red", "white"])
        )
        == 4
    )
    assert contents(a) == ["green", "blue", "red", "white"]
    assert contents(b) == ["green", "blue", "white"]


def test_reverse_stack():
    stack = stack_of([1, 2, 3, 4])
    reverse_stack(stack)
    assert contents(stack) == [4, 3, 2, 1]


def test_queue_solutions():
    assert (
        hot_potato(
            ["Ana", "Luis", "Sofía", "Pedro", "Marta", "Juan"],
            7,
        )
        == "Sofía"
    )
    recent = RecentMessages(3)
    for message in ["a", "b", "c", "d", "e"]:
        recent.add(message)
    assert recent.all() == ["c", "d", "e"]
    assert recent.all() == ["c", "d", "e"]


def test_priority_solutions():
    tasks = [
        Job("T1", 3),
        Job("T2", 100),
        Job("T3", 99),
        Job("T4", 3),
        Job("T5", 1000),
    ]
    assert process_in_order(tasks) == [
        "T5",
        "T2",
        "T3",
        "T1",
        "T4",
    ]
    low = LowestFirstQueue()
    for task in tasks:
        low.enqueue(task)
    assert [low.dequeue().name for _ in range(5)] == [
        "T1",
        "T4",
        "T3",
        "T2",
        "T5",
    ]
    with pytest.raises(IndexError):
        low.dequeue()


def test_shortest_route():
    maze = ["S.#.....", ".##.###.", "......#E"]
    route = shortest_route(maze)
    assert (
        route[0] == (0, 0)
        and route[-1] == (2, 7)
        and len(route) == 14
    )
    assert shortest_route(["S#E"]) == []


def test_challenges():
    queue = QueueWithTwoStacks()
    for i in range(5):
        queue.enqueue(i)
    assert queue.dequeue() == 0
    queue.enqueue(5)
    assert [queue.dequeue() for _ in range(5)] == [
        1,
        2,
        3,
        4,
        5,
    ]
    assert queue.size() == 0
    mins = MinStack()
    for value in [5, 3, 7, 3, 1]:
        mins.push(value)
    assert mins.min() == 1
    mins.pop()
    assert mins.min() == 3
    original = stack_of([1, 2, 3])
    mirror = mirror_stack(original)
    assert contents(mirror) == [3, 2, 1]
    assert contents(original) == [1, 2, 3]


def test_to_binary_rejects_negative():
    with pytest.raises(ValueError):
        to_binary(-5)


def test_infix_to_postfix_rejects_open_parenthesis():
    with pytest.raises(ValueError):
        infix_to_postfix("( 1 + 2")
