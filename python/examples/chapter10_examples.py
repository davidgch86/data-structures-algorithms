"""Every snippet of chapter 10 that prints something."""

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

plates: LinkedStack[str] = LinkedStack()
for plate in ["blue", "red", "green"]:
    plates.push(plate)
print(plates.pop(), plates.peek(), plates.size())
# green red 2

small: ArrayStack[int] = ArrayStack(2)
small.push(1)
small.push(2)
print(small.is_full())
# True

print(is_balanced("f(a[0], {b: 1})"), is_balanced("(]"))
# True False
print(evaluate_postfix("3 4 + 2 *"))
# 14.0

line: LinkedQueue[str] = LinkedQueue()
for person in ["Ana", "Luis", "Sofía"]:
    line.enqueue(person)
print(line.dequeue(), line.size())
# Ana 2

ring: CircularQueue[int] = CircularQueue(3)
for n in [1, 2, 3]:
    ring.enqueue(n)
ring.dequeue()
# reuses the slot freed at the start
ring.enqueue(4)
print([ring.dequeue() for _ in range(3)])
# [2, 3, 4]

jobs = JobQueue()
for name, priority in [
    ("T1", 3),
    ("T2", 100),
    ("T3", 99),
    ("T4", 3),
    ("T5", 1000),
]:
    jobs.enqueue(Job(name, priority))
print(jobs.names())
# ['T5', 'T2', 'T3', 'T1', 'T4']

maze = [
    "S.#.....",
    ".##.###.",
    "......#E",
]
print(shortest_path(maze))
# 13
