"""Greedy algorithms: take the best-looking option at every
step.
"""

from dataclasses import dataclass

# Costa Rican coins, largest first
COLONES = [500, 100, 50, 25, 10, 5]


def greedy_change(amount: int, coins: list[int]) -> list[int]:
    if any(coin <= 0 for coin in coins):
        raise ValueError("coins must be positive")
    result: list[int] = []
    for coin in sorted(coins, reverse=True):
        while amount >= coin:
            amount -= coin
            result.append(coin)
    if amount != 0:
        raise ValueError(
            "the amount cannot be paid exactly with these coins"
        )
    return result


@dataclass(frozen=True)
class Meeting:
    name: str
    start: int  # minutes since midnight, or any unit you like
    end: int


def select_meetings(meetings: list[Meeting]) -> list[Meeting]:
    chosen: list[Meeting] = []
    last_end = float("-inf")
    # earliest end first
    for meeting in sorted(meetings, key=lambda m: m.end):
        if meeting.start >= last_end:
            chosen.append(meeting)
            last_end = meeting.end
    return chosen


@dataclass(frozen=True)
class Item:
    name: str
    weight: float
    value: float

    @property
    def ratio(self) -> float:
        return self.value / self.weight


def fractional_knapsack(
    items: list[Item], capacity: float
) -> float:
    total = 0.0
    for item in sorted(
        items, key=lambda i: i.ratio, reverse=True
    ):
        if capacity <= 0:
            break
        # the whole item, or the piece that fits
        taken = min(item.weight, capacity)
        total += taken * item.ratio
        capacity -= taken
    return total


def greedy_knapsack_01(
    items: list[Item], capacity: float
) -> list[Item]:
    """Greedy by ratio for whole items. Fast, but not always
    optimal.
    """
    chosen: list[Item] = []
    for item in sorted(
        items, key=lambda i: i.ratio, reverse=True
    ):
        if item.weight <= capacity:
            chosen.append(item)
            capacity -= item.weight
    return chosen
