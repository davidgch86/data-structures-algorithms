"""The algorithms we analyze in chapter 2."""


def find_max(values: list[int]) -> int:
    if not values:
        raise ValueError("values must not be empty")
    best = values[0]
    for value in values[1:]:
        if value > best:
            best = value
    return best


def linear_search(items: list[int], target: int) -> int:
    for i in range(len(items)):
        if items[i] == target:
            return i
    return -1


def binary_search(sorted_items: list[int], target: int) -> int:
    low, high = 0, len(sorted_items) - 1
    while low <= high:
        mid = (low + high) // 2
        if sorted_items[mid] == target:
            return mid
        if sorted_items[mid] < target:
            low = mid + 1  # discard the left half
        else:
            high = mid - 1  # discard the right half
    return -1


def has_duplicates(items: list[int]) -> bool:
    n = len(items)
    for i in range(n):
        for j in range(i + 1, n):
            if items[i] == items[j]:
                return True
    return False


def has_duplicates_fast(items: list[int]) -> bool:
    seen: set[int] = set()
    for item in items:
        if item in seen:
            return True
        seen.add(item)
    return False
