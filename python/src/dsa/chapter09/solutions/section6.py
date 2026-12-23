"""Section 9.6: measuring costs."""

from collections import deque
from time import perf_counter


def measure_front_insertions(n: int) -> tuple[float, float]:
    """Exercise 9.6.1: seconds to add n items at the front of a
    list and of a deque.
    """
    start = perf_counter()
    items: list[int] = []
    for i in range(n):
        items.insert(0, i)  # O(n) each time
    list_seconds = perf_counter() - start

    start = perf_counter()
    queue: deque[int] = deque()
    for i in range(n):
        queue.appendleft(i)  # O(1) each time
    deque_seconds = perf_counter() - start

    return list_seconds, deque_seconds


if __name__ == "__main__":
    for size in (1_000, 10_000, 100_000):
        list_time, deque_time = measure_front_insertions(size)
        print(
            f"{size:>7}  list: {list_time:.4f} s   deque: "
            f"{deque_time:.4f} s"
        )
