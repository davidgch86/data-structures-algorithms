"""Instrumented versions that count steps instead of measuring
time.
"""


def linear_search_comparisons(
    items: list[int], target: int
) -> int:
    comparisons = 0
    for item in items:
        comparisons += 1
        if item == target:
            break
    return comparisons


def binary_search_comparisons(
    sorted_items: list[int], target: int
) -> int:
    comparisons = 0
    low, high = 0, len(sorted_items) - 1
    while low <= high:
        mid = (low + high) // 2
        comparisons += 1
        if sorted_items[mid] == target:
            break
        if sorted_items[mid] < target:
            low = mid + 1
        else:
            high = mid - 1
    return comparisons


def has_duplicates_comparisons(items: list[int]) -> int:
    comparisons = 0
    n = len(items)
    for i in range(n):
        for j in range(i + 1, n):
            comparisons += 1
            if items[i] == items[j]:
                return comparisons
    return comparisons


def halving_steps(n: int) -> int:
    steps = 0
    while n > 1:
        n //= 2
        steps += 1
    return steps
