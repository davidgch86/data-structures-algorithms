"""Chapter 6 challenges."""


def edit_distance(a: str, b: str) -> int:
    """Fewest insertions, deletions or replacements that turn a
    into b.
    """
    dist = [[0] * (len(b) + 1) for _ in range(len(a) + 1)]
    for i in range(len(a) + 1):
        dist[i][0] = i
    for j in range(len(b) + 1):
        dist[0][j] = j
    for i in range(1, len(a) + 1):
        for j in range(1, len(b) + 1):
            if a[i - 1] == b[j - 1]:
                dist[i][j] = dist[i - 1][j - 1]
            else:
                dist[i][j] = 1 + min(
                    dist[i - 1][j],
                    dist[i][j - 1],
                    dist[i - 1][j - 1],
                )
    return dist[len(a)][len(b)]


def longest_increasing_subsequence(values: list[int]) -> int:
    """Length of the longest strictly increasing subsequence,
    O(n^2).
    """
    if not values:
        return 0
    # ending[i]: longest one that ends at values[i]
    ending = [1] * len(values)
    for i in range(len(values)):
        for j in range(i):
            if values[j] < values[i]:
                ending[i] = max(ending[i], ending[j] + 1)
    return max(ending)


def first_greedy_failure_dp(
    coins: list[int], limit: int
) -> int | None:
    """First amount where the greedy change is not optimal,
    checked with a DP table.
    """
    impossible = limit + 1
    best = [0] + [impossible] * limit
    for value in range(1, limit + 1):
        for coin in coins:
            if coin <= value:
                best[value] = min(
                    best[value], best[value - coin] + 1
                )
    for amount in range(1, limit + 1):
        if best[amount] == impossible:
            continue
        rest, count = amount, 0
        for coin in sorted(coins, reverse=True):
            count += rest // coin
            rest %= coin
        # greedy got stuck, or used too many coins
        if rest != 0 or count != best[amount]:
            return amount
    return None
