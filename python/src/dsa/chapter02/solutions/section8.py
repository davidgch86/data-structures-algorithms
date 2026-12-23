"""Section 2.8: analyzing code step by step."""


def common_elements_slow(
    a: list[int], b: list[int]
) -> list[int]:
    # 'in' on a list is O(m): O(n * m) in total
    return [x for x in a if x in b]


def common_elements(a: list[int], b: list[int]) -> list[int]:
    in_b = set(b)  # O(m)
    # O(n): 'in' on a set is O(1) on average
    return [x for x in a if x in in_b]


def has_pair_with_sum(
    sorted_items: list[int], target: int
) -> bool:
    left, right = 0, len(sorted_items) - 1
    while left < right:
        total = sorted_items[left] + sorted_items[right]
        if total == target:
            return True
        if total < target:
            left += 1
        else:
            right -= 1
    return False
