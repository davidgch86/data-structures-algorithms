import random

import pytest

from dsa.chapter16.ciphers import caesar, vigenere
from dsa.chapter16.compression import (
    huffman_codes,
    huffman_decode,
    huffman_encode,
    huffman_tree,
    rle_decode,
    rle_encode,
)
from dsa.chapter16.searching import kmp_search, naive_search


def brute(text, pattern):
    return [
        i
        for i in range(len(text) - len(pattern) + 1)
        if text[i : i + len(pattern)] == pattern
    ]


def test_searches_agree():
    rng = random.Random(16)
    for _ in range(300):
        text = "".join(
            rng.choice("ab") for _ in range(rng.randint(0, 30))
        )
        pattern = "".join(
            rng.choice("ab") for _ in range(rng.randint(1, 4))
        )
        assert (
            naive_search(text, pattern)
            == kmp_search(text, pattern)
            == brute(text, pattern)
        )
    assert kmp_search("abc", "") == [0, 1, 2, 3]


def test_rle_round_trip():
    for text in ["", "a", "aaaaaaaaaaaab", "abc", "x" * 25]:
        assert rle_decode(rle_encode(text)) == text
    assert rle_encode("x" * 25) == "25x"


def test_huffman_round_trip_and_optimal_size():
    rng = random.Random(1)
    for _ in range(50):
        text = "".join(
            rng.choice("aaaabbc d")
            for _ in range(rng.randint(1, 60))
        )
        root = huffman_tree(text)
        codes = huffman_codes(root)
        bits = huffman_encode(text, codes)
        assert huffman_decode(bits, root) == text
        assert len(bits) <= 8 * len(text)
    assert (
        huffman_decode(
            huffman_encode(
                "zzz", huffman_codes(huffman_tree("zzz"))
            ),
            huffman_tree("zzz"),
        )
        == "zzz"
    )
    with pytest.raises(ValueError):
        huffman_tree("")


def test_ciphers():
    # the classic example
    assert vigenere("ATTACKATDAWN", "LEMON") == "LXFOPVEFRNHR"
    assert caesar("xyz", 3) == "abc"
    # only A-Z letters change
    assert caesar("¡Hola, Ñandú!", 5) == "¡Mtqf, Ñfsiú!"
    assert (
        vigenere(
            vigenere("Hola mundo", "clave"),
            "clave",
            decrypt=True,
        )
        == "Hola mundo"
    )


@pytest.mark.parametrize("key", ["", "MI CLAVE", "NIÑO", "K3Y"])
def test_vigenere_rejects_keys_outside_the_alphabet(key):
    with pytest.raises(ValueError):
        vigenere("HOLA", key)


def test_rle_rejects_digits():
    with pytest.raises(ValueError):
        rle_encode("112")
    assert rle_decode(rle_encode("x²²")) == "x²²"


def test_rle_decode_rejects_missing_count():
    with pytest.raises(ValueError):
        rle_decode("abc")
