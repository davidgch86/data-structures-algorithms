"""Section 4.3: the fractional knapsack."""

from dsa.chapter04.greedy import Item


def fractional_plan(
    items: list[Item], capacity: float
) -> list[tuple[str, float]]:
    """Return (item name, fraction taken) in the order the items
    are loaded.
    """
    plan: list[tuple[str, float]] = []
    for item in sorted(
        items, key=lambda i: i.ratio, reverse=True
    ):
        if capacity <= 0:
            break
        taken = min(item.weight, capacity)
        plan.append((item.name, taken / item.weight))
        capacity -= taken
    return plan
