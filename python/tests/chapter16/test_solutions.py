from dsa.chapter16.ciphers import caesar
from dsa.chapter16.compression import (
    huffman_codes,
    huffman_tree,
    rle_encode,
)
from dsa.chapter16.solutions.challenges import (
    break_caesar,
    is_rotation,
    rabin_karp,
)
from dsa.chapter16.solutions.section1 import (
    count_overlapping,
    is_palindrome,
)
from dsa.chapter16.solutions.section2 import (
    longest_border,
    shortest_period,
)
from dsa.chapter16.solutions.section3 import rle_bits, rle_ratio
from dsa.chapter16.solutions.section4 import (
    average_bits,
    is_prefix_free,
)
from dsa.chapter16.solutions.section5 import (
    letter_frequencies,
    rot13,
)


def test_section1():
    assert (
        count_overlapping("aaa", "aa") == 2
        and count_overlapping("abc", "d") == 0
    )
    assert is_palindrome("Anita lava la tina")
    assert is_palindrome("Dábale arroz a la zorra el abad")
    assert not is_palindrome("estructuras")


def test_section2():
    assert shortest_period("abcabcabc") == 3
    assert shortest_period("abcab") == 5
    assert shortest_period("") == 0
    assert (
        longest_border("abacaba") == "aba"
        and longest_border("") == ""
    )


def test_section3():
    assert rle_bits("0000111100") == [4, 4, 2]
    assert rle_bits("1100") == [0, 2, 2]
    text = "GGGGGAAACCTTTTTT"
    assert rle_ratio(text, rle_encode(text)) < 1
    assert rle_ratio("abc", rle_encode("abc")) == 2


def test_section4():
    text = "abracadabra"
    codes = huffman_codes(huffman_tree(text))
    assert average_bits(text, codes) == 23 / 11
    assert is_prefix_free(codes)
    assert not is_prefix_free({"a": "0", "b": "01"})


def test_section5():
    assert (
        rot13(rot13("Hola")) == "Hola" and rot13("abc") == "nop"
    )
    freqs = letter_frequencies("aab!")
    assert freqs["A"] == 2 / 3 and freqs["Z"] == 0
    assert letter_frequencies("123") == {}


def test_challenges():
    message = (
        "En un lugar de la Mancha, de cuyo nombre no quiero "
        "acordarme, no ha mucho tiempo "
        "que vivia un hidalgo de los de lanza en astillero, "
        "adarga antigua y rocin flaco"
    )
    for shift in [1, 7, 13, 25]:
        assert break_caesar(caesar(message, shift)) == shift
    assert is_rotation("lavida", "idalav") and not is_rotation(
        "abc", "acb"
    )
    assert rabin_karp("abracadabra", "abra") == [0, 7]
    assert rabin_karp("ab", "abc") == []


def test_rabin_karp_finds_the_empty_pattern_everywhere():
    assert rabin_karp("abc", "") == [0, 1, 2, 3]
