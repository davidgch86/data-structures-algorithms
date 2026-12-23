import random

import pytest

from dsa.chapter10.applications import (
    evaluate_postfix,
    is_balanced,
    shortest_path,
)
from dsa.chapter10.queues import (
    CircularQueue,
    Job,
    JobQueue,
    LinkedQueue,
)
from dsa.chapter10.stacks import ArrayStack, LinkedStack


@pytest.mark.parametrize(
    "make", [lambda: ArrayStack(100), LinkedStack]
)
def test_stacks_are_lifo(make):
    stack = make()
    assert stack.is_empty() and stack.size() == 0
    for i in range(10):
        stack.push(i)
    assert stack.peek() == 9 and stack.size() == 10
    assert [stack.pop() for _ in range(10)] == list(
        range(9, -1, -1)
    )
    with pytest.raises(IndexError):
        stack.pop()
    with pytest.raises(IndexError):
        stack.peek()


def test_array_stack_overflow():
    stack = ArrayStack(1)
    stack.push("x")
    with pytest.raises(OverflowError):
        stack.push("y")


@pytest.mark.parametrize(
    "make", [lambda: CircularQueue(5), LinkedQueue]
)
def test_queues_are_fifo_against_a_model(make):
    rng = random.Random(1)
    queue, model = make(), []
    for _ in range(500):
        if model and (len(model) == 5 or rng.random() < 0.5):
            assert queue.dequeue() == model.pop(0)
        else:
            value = rng.randint(0, 99)
            queue.enqueue(value)
            model.append(value)
        assert queue.size() == len(
            model
        ) and queue.is_empty() == (not model)


def test_empty_and_full_queues():
    with pytest.raises(IndexError):
        LinkedQueue().dequeue()
    ring = CircularQueue(1)
    ring.enqueue(1)
    assert ring.is_full()
    with pytest.raises(OverflowError):
        ring.enqueue(2)


def test_task_queue_keeps_arrival_order_for_ties():
    queue = JobQueue()
    for name, priority in [
        ("a", 1),
        ("b", 5),
        ("c", 1),
        ("d", 5),
    ]:
        queue.enqueue(Job(name, priority))
    assert queue.names() == ["b", "d", "a", "c"]
    assert queue.dequeue().name == "b"
    with pytest.raises(IndexError):
        JobQueue().dequeue()


@pytest.mark.parametrize(
    ("text", "expected"),
    [
        ("", True),
        ("()[]{}", True),
        ("([{}])", True),
        ("(]", False),
        ("((", False),
        ("))", False),
    ],
)
def test_is_balanced(text, expected):
    assert is_balanced(text) == expected


def test_evaluate_postfix():
    assert evaluate_postfix("7 2 3 * + 4 -") == 9
    assert evaluate_postfix("10 4 /") == 2.5
    with pytest.raises(ValueError):
        evaluate_postfix("1 2")


def test_shortest_path():
    assert shortest_path(["SE"]) == 1
    assert shortest_path(["S#E"]) == -1
    assert shortest_path(["S..", ".#.", "..E"]) == 4
