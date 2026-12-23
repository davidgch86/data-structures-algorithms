"""Section 4.4: backtracking."""

from dsa.chapter04.backtracking import min_coins
from dsa.chapter04.greedy import greedy_change


def first_greedy_failure(
    coins: list[int], limit: int
) -> int | None:
    """Smallest amount up to limit where greedy uses more coins
    than the optimum.
    """
    for amount in range(1, limit + 1):
        best = min_coins(amount, coins)
        if best is None:
            continue
        try:
            greedy = greedy_change(amount, coins)
        except ValueError:
            return amount
        if len(greedy) > len(best):
            return amount
    return None


def subset_sum(
    numbers: list[int], target: int
) -> list[int] | None:
    chosen: list[int] = []

    def explore(index: int, remaining: int) -> bool:
        if remaining == 0:
            return True
        if index == len(numbers) or remaining < 0:
            return False
        chosen.append(numbers[index])
        if explore(index + 1, remaining - numbers[index]):
            return True
        chosen.pop()
        return explore(index + 1, remaining)

    return list(chosen) if explore(0, target) else None
