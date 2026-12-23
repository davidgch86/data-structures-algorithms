import math
import random

import pytest

from dsa.chapter14.avl import AVLNode, AVLTree, balance_factor
from dsa.chapter14.binary_tree import (
    BinaryNode,
    height,
    inorder,
    level_order,
    postorder,
    preorder,
)
from dsa.chapter14.bst import BinarySearchTree
from dsa.chapter14.trees import (
    TreeNode,
    tree_degree,
    tree_height,
    tree_weight,
)


def test_general_tree_measures():
    assert (
        tree_height(None),
        tree_weight(None),
        tree_degree(None),
    ) == (0, 0, 0)
    leaf = TreeNode(1)
    assert (
        tree_height(leaf),
        tree_weight(leaf),
        tree_degree(leaf),
    ) == (1, 1, 0)


def test_traversals_of_empty_and_single():
    assert level_order(None) == [] and height(None) == 0
    assert inorder(BinaryNode(5)) == [5]


def test_bst_against_a_set():
    rng = random.Random(14)
    tree = BinarySearchTree()
    model = set()
    for _ in range(2000):
        v = rng.randint(0, 200)
        if v in model and rng.random() < 0.5:
            tree.remove(v)
            model.remove(v)
        else:
            tree.insert(v)
            model.add(v)
        assert tree.size() == len(model)
    assert tree.to_list() == sorted(model)
    for v in range(-1, 202):
        assert tree.contains(v) == (v in model)
    with pytest.raises(KeyError):
        tree.remove(-1)
    with pytest.raises(ValueError):
        BinarySearchTree().minimum()
    with pytest.raises(ValueError):
        BinarySearchTree().maximum()


def check_avl(node):
    """Returns the height after checking heights, balance and
    order.
    """
    if node is None:
        return 0
    lh, rh = check_avl(node.left), check_avl(node.right)
    assert node.height == 1 + max(lh, rh)
    assert abs(balance_factor(node)) <= 1
    if node.left:
        assert node.left.value < node.value
    if node.right:
        assert node.value < node.right.value
    return node.height


def test_avl_stays_balanced():
    tree = AVLTree()
    # the worst input for a plain BST
    for v in range(1, 1025):
        tree.insert(v)
    assert (
        check_avl(tree.root)
        == tree.height()
        <= 1.45 * math.log2(1026)
    )
    assert tree.preorder()[0] == tree.root.value
    # duplicates are ignored
    tree.insert(5)
    assert len(tree.preorder()) == 1024
    rng = random.Random(2)
    other = AVLTree()
    for _ in range(500):
        other.insert(rng.randint(0, 10_000))
    check_avl(other.root)
    assert (
        AVLTree().preorder() == [] and AVLTree().height() == 0
    )


def test_avl_node_defaults():
    assert AVLNode(3).height == 1


@pytest.mark.parametrize(
    "traverse", [preorder, inorder, postorder]
)
def test_traversals_build_a_single_list(traverse):
    """Each node adds its value once, so a chain keeps all."""
    chain = None
    for value in range(500):
        chain = BinaryNode(value, chain)
    assert sorted(traverse(chain)) == list(range(500))
    assert traverse(None) == []
