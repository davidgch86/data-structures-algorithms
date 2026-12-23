"""Section 6.6: the longest common subsequence."""


def lcs_length(a: str, b: str) -> int:
    """Length of the LCS keeping only two rows of the table."""
    previous = [0] * (len(b) + 1)
    for i in range(1, len(a) + 1):
        current = [0] * (len(b) + 1)
        for j in range(1, len(b) + 1):
            if a[i - 1] == b[j - 1]:
                current[j] = previous[j - 1] + 1
            else:
                current[j] = max(previous[j], current[j - 1])
        previous = current
    return previous[len(b)]


def longest_common_substring(a: str, b: str) -> str:
    """Longest run of CONSECUTIVE letters that appears in both
    texts.
    """
    best_length, best_end = 0, 0
    length = [[0] * (len(b) + 1) for _ in range(len(a) + 1)]
    for i in range(1, len(a) + 1):
        for j in range(1, len(b) + 1):
            if a[i - 1] == b[j - 1]:
                length[i][j] = length[i - 1][j - 1] + 1
                if length[i][j] > best_length:
                    best_length, best_end = length[i][j], i
    return a[best_end - best_length : best_end]
