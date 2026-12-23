"""Section 6.3: the recipe, with coins."""


def coin_ways(amount: int, coins: list[int]) -> int:
    """How many different combinations of coins add up to amount
    (order does not matter).
    """
    if any(coin <= 0 for coin in coins):
        raise ValueError("coins must be positive")
    ways = [1] + [0] * amount
    # coin by coin, so each combination is counted once
    for coin in coins:
        for value in range(coin, amount + 1):
            ways[value] += ways[value - coin]
    return ways[amount]


def min_coins_list(
    amount: int, coins: list[int]
) -> list[int] | None:
    """The coins themselves, not only how many."""
    impossible = amount + 1
    best = [0] + [impossible] * amount
    # last[v]: the coin used last to reach v
    last = [0] * (amount + 1)
    for value in range(1, amount + 1):
        for coin in coins:
            if (
                coin <= value
                and best[value - coin] + 1 < best[value]
            ):
                best[value] = best[value - coin] + 1
                last[value] = coin
    if best[amount] == impossible:
        return None
    result: list[int] = []
    while amount > 0:
        result.append(last[amount])
        amount -= last[amount]
    return result
