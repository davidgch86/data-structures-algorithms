"""Every snippet of chapter 16 that prints something."""

from dsa.chapter16.ciphers import caesar, vigenere
from dsa.chapter16.compression import (
    huffman_codes,
    huffman_decode,
    huffman_encode,
    huffman_tree,
    rle_decode,
    rle_encode,
)
from dsa.chapter16.searching import (
    kmp_search,
    naive_search,
    prefix_table,
)

text = "abracadabra"
print(naive_search(text, "abra"), kmp_search(text, "abra"))
# [0, 7] [0, 7]
print(prefix_table("abacabab"))
# [0, 0, 1, 0, 1, 2, 3, 2]

code = rle_encode("GGGGGAAACCTTTTTT")
print(code, rle_decode(code) == "GGGGGAAACCTTTTTT")
# 5G3A2C6T True

root = huffman_tree(text)
codes = huffman_codes(root)
print(codes)
# {'a': '0', 'c': '100', 'd': '101', 'b': '110', 'r': '111'}
bits = huffman_encode(text, codes)
print(len(bits), 8 * len(text), huffman_decode(bits, root))
# 23 88 abracadabra

secret = caesar("Ataque al amanecer", 3)
print(secret, "|", caesar(secret, -3))
# Dwdtxh do dpdqhfhu | Ataque al amanecer
hidden = vigenere("Ataque al amanecer", "LIMON")
print(hidden, "|", vigenere(hidden, "LIMON", decrypt=True))
# Lbmehp ix ozlvqqrc | Ataque al amanecer
