"""Section 3.2: the call stack."""


def sum_to_trace(
    n: int, depth: int = 0
) -> tuple[int, list[str]]:
    indent = "  " * depth
    if n == 0:
        return 0, [f"{indent}sum_to(0) returns 0"]
    below, inner = sum_to_trace(n - 1, depth + 1)
    result = n + below
    return result, [
        f"{indent}sum_to({n}) calls sum_to({n - 1})",
        *inner,
        f"{indent}sum_to({n}) returns {result}",
    ]


def max_depth_reached(limit: int) -> int:
    """Recurse until the language stops us and report how deep
    we got.
    """

    def dive(depth: int) -> int:
        if depth == limit:
            return depth
        try:
            return dive(depth + 1)
        except RecursionError:
            return depth

    return dive(0)
