"""Section 4.1: the greedy idea."""

from dsa.chapter04.greedy import greedy_change


def change_breakdown(
    amount: int, coins: list[int]
) -> dict[int, int]:
    breakdown: dict[int, int] = {}
    for coin in greedy_change(amount, coins):
        breakdown[coin] = breakdown.get(coin, 0) + 1
    return breakdown
