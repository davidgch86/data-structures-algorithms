"""Section 6.5: the 0/1 knapsack."""


def knapsack_one_row(
    weights: list[int], values: list[int], capacity: int
) -> int:
    """Same answer as the table, keeping only one row of
    capacity + 1 values.
    """
    best = [0] * (capacity + 1)
    for weight, value in zip(weights, values, strict=True):
        # right to left: each item used once
        for c in range(capacity, weight - 1, -1):
            best[c] = max(best[c], best[c - weight] + value)
    return best[capacity]


def unbounded_knapsack(
    weights: list[int], values: list[int], capacity: int
) -> int:
    """Every item can be taken as many times as you want."""
    best = [0] * (capacity + 1)
    for c in range(1, capacity + 1):
        for weight, value in zip(weights, values, strict=True):
            if weight <= c:
                best[c] = max(best[c], best[c - weight] + value)
    return best[capacity]
