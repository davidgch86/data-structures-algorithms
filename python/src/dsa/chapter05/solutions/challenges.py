"""Chapter 5 challenges."""


def karatsuba(x: int, y: int) -> int:
    """Multiply two non-negative integers with three recursive
    products instead of four.
    """
    if x < 10 or y < 10:
        return x * y
    half = max(len(str(x)), len(str(y))) // 2
    power: int = 10**half
    high_x, low_x = divmod(x, power)
    high_y, low_y = divmod(y, power)
    high = karatsuba(high_x, high_y)
    low = karatsuba(low_x, low_y)
    middle = (
        karatsuba(high_x + low_x, high_y + low_y) - high - low
    )
    return high * power * power + middle * power + low


def count_inversions(values: list[int]) -> int:
    """Pairs i < j with values[i] > values[j], counted while
    merge sorting.
    """

    def sort_count(items: list[int]) -> tuple[list[int], int]:
        if len(items) <= 1:
            return items, 0
        middle = len(items) // 2
        left, left_count = sort_count(items[:middle])
        right, right_count = sort_count(items[middle:])
        merged: list[int] = []
        count = left_count + right_count
        i = j = 0
        while i < len(left) and j < len(right):
            if left[i] <= right[j]:
                merged.append(left[i])
                i += 1
            else:
                merged.append(right[j])
                # right[j] jumps over every value left in left
                count += len(left) - i
                j += 1
        return merged + left[i:] + right[j:], count

    return sort_count(list(values))[1]


def kadane(values: list[int]) -> int:
    """Largest sum of a non-empty run, in one pass: O(n)."""
    best = current = values[0]
    for value in values[1:]:
        # extend the run or start a new one
        current = max(value, current + value)
        best = max(best, current)
    return best
