"""Section 4.5: the 0/1 knapsack with backtracking."""

from dsa.chapter04.greedy import Item


def knapsack_nodes(
    items: list[Item], capacity: float, prune: bool
) -> int:
    """Count the calls the search makes, with or without the
    optimistic-bound pruning.
    """
    ordered = sorted(items, key=lambda i: i.ratio, reverse=True)
    best = 0.0
    nodes = 0

    def bound(index: int, room: float, value: float) -> float:
        # fractional knapsack of what is left
        for item in ordered[index:]:
            taken = min(item.weight, room)
            value += taken * item.ratio
            room -= taken
            if room <= 0:
                break
        return value

    def explore(index: int, room: float, value: float) -> None:
        nonlocal best, nodes
        nodes += 1
        best = max(best, value)
        if index == len(ordered):
            return
        if prune and bound(index, room, value) <= best:
            # even the optimistic guess cannot win
            return
        item = ordered[index]
        if item.weight <= room:
            explore(
                index + 1,
                room - item.weight,
                value + item.value,
            )
        explore(index + 1, room, value)

    explore(0, capacity, 0.0)
    return nodes
