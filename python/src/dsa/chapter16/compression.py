"""Lossless compression: run-length encoding and Huffman
coding."""

import heapq
from collections import Counter
from dataclasses import dataclass
from itertools import groupby


def rle_encode(text: str) -> str:
    """Replace each run of a repeated letter by its length and
    the letter: 'GGGAA' -> '3G2A'. Digits are not allowed: the
    decoder would take them for lengths.
    """
    if any(ch.isdecimal() for ch in text):
        raise ValueError("the text cannot contain digits")
    return "".join(
        f"{len(list(run))}{ch}" for ch, run in groupby(text)
    )


def rle_decode(code: str) -> str:
    result = []
    count = 0
    for ch in code:
        if ch.isdecimal():
            # runs can be longer than 9
            count = 10 * count + int(ch)
        else:
            if count == 0:
                raise ValueError(f"no count before {ch!r}")
            result.append(ch * count)
            count = 0
    return "".join(result)


@dataclass
class HuffmanNode:
    weight: int
    # only leaves have a symbol
    symbol: str | None = None
    left: "HuffmanNode | None" = None
    right: "HuffmanNode | None" = None


def huffman_tree(text: str) -> HuffmanNode:
    """Join the two lightest trees again and again until one
    tree is left.
    """
    if not text:
        raise ValueError(
            "cannot build a tree for an empty text"
        )
    # breaks ties the same way every time
    order = 0
    heap: list[tuple[int, int, HuffmanNode]] = []
    for symbol, weight in sorted(Counter(text).items()):
        heap.append(
            (weight, order, HuffmanNode(weight, symbol))
        )
        order += 1
    heapq.heapify(heap)
    while len(heap) > 1:
        # the two least frequent trees...
        w1, _, first = heapq.heappop(heap)
        w2, _, second = heapq.heappop(heap)
        heapq.heappush(
            heap,
            (
                w1 + w2,
                order,
                HuffmanNode(w1 + w2, None, first, second),
            ),
        )
        # ...become children of a new node
        order += 1
    return heap[0][2]


def huffman_codes(root: HuffmanNode) -> dict[str, str]:
    """Walk the binary trie: left adds a 0, right adds a 1; a
    leaf's path is its code.
    """
    codes: dict[str, str] = {}

    def walk(node: HuffmanNode, path: str) -> None:
        if node.symbol is not None:
            # a text with one symbol still needs a bit
            codes[node.symbol] = path or "0"
            return
        assert node.left is not None and node.right is not None
        walk(node.left, path + "0")
        walk(node.right, path + "1")

    walk(root, "")
    return codes


def huffman_encode(text: str, codes: dict[str, str]) -> str:
    return "".join(codes[ch] for ch in text)


def huffman_decode(bits: str, root: HuffmanNode) -> str:
    """Follow the bits down the trie; every time we reach a
    leaf, write its symbol and restart.
    """
    if root.symbol is not None:
        return root.symbol * len(bits)
    result = []
    node = root
    for bit in bits:
        child = node.left if bit == "0" else node.right
        assert child is not None
        node = child
        if node.symbol is not None:
            result.append(node.symbol)
            node = root
    return "".join(result)
