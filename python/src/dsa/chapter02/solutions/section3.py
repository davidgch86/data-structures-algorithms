"""Section 2.3: counting steps."""


def count_pair_checks(n: int) -> int:
    checks = 0
    for i in range(n):
        for _ in range(i + 1, n):
            checks += 1
    return checks


def pair_checks_formula(n: int) -> int:
    return n * (n - 1) // 2


def digit_loop_steps(n: int) -> int:
    steps = 0
    while n > 0:
        n //= 10
        steps += 1
    return steps
