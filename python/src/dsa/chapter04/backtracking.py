"""Backtracking: try a choice, explore, and undo it if it leads
nowhere.
"""

from dsa.chapter04.greedy import Item


def min_coins(
    amount: int, coins: list[int]
) -> list[int] | None:
    best: list[int] | None = None
    chosen: list[int] = []

    def explore(remaining: int, start: int) -> None:
        nonlocal best
        if best is not None and len(chosen) >= len(best):
            # prune: cannot beat the best
            return
        if remaining == 0:
            # a better solution
            best = list(chosen)
            return
        for i in range(start, len(coins)):
            if coins[i] <= remaining:
                chosen.append(coins[i])  # choose
                explore(remaining - coins[i], i)  # explore
                chosen.pop()  # undo

    explore(amount, 0)
    return best


def knapsack(
    items: list[Item], capacity: float
) -> tuple[float, list[Item]]:
    best_value = 0.0
    best_items: list[Item] = []
    chosen: list[Item] = []

    def explore(index: int, room: float, value: float) -> None:
        nonlocal best_value, best_items
        if value > best_value:
            best_value, best_items = value, list(chosen)
        if index == len(items):
            return
        item = items[index]
        # option 1: take it
        if item.weight <= room:
            chosen.append(item)
            explore(
                index + 1,
                room - item.weight,
                value + item.value,
            )
            chosen.pop()
        # option 2: leave it
        explore(index + 1, room, value)

    explore(0, capacity, 0.0)
    return best_value, best_items


def n_queens(n: int) -> list[int] | None:
    """Return the column of the queen in each row, or None if
    there is no solution.
    """
    columns: list[int] = []

    def is_safe(col: int) -> bool:
        row = len(columns)
        for r, c in enumerate(columns):
            # same column or same diagonal
            if c == col or abs(c - col) == row - r:
                return False
        return True

    def place() -> bool:
        if len(columns) == n:
            return True
        for col in range(n):
            if is_safe(col):
                columns.append(col)
                if place():
                    return True
                columns.pop()
        return False

    return list(columns) if place() else None
