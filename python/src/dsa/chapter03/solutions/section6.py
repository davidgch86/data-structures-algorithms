"""Section 3.6: tail recursion and loops."""


def sum_list_tail(
    values: list[int], index: int = 0, accumulator: int = 0
) -> int:
    if index == len(values):
        return accumulator
    return sum_list_tail(
        values, index + 1, accumulator + values[index]
    )


def sum_list_loop(values: list[int]) -> int:
    accumulator = 0
    for index in range(len(values)):
        accumulator += values[index]
    return accumulator


def russian_multiply_iterative(a: int, b: int) -> int:
    if a < 0:
        raise ValueError("a cannot be negative")
    result = 0
    while a > 0:
        if a % 2 == 1:
            result += b
        a //= 2
        b *= 2
    return result
