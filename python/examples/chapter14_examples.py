"""Every snippet of chapter 14 that prints something."""

from dsa.chapter14.avl import AVLTree
from dsa.chapter14.binary_tree import (
    BinaryNode,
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

family = TreeNode(
    "Rosa",
    [
        TreeNode(
            "Ana",
            [
                TreeNode("Luis"),
                TreeNode("Sofía"),
                TreeNode("Marta"),
            ],
        ),
        TreeNode("Carlos"),
    ],
)
print(
    tree_height(family),
    tree_weight(family),
    tree_degree(family),
)
# 3 6 3

root = BinaryNode(
    "A",
    BinaryNode("B", BinaryNode("D"), BinaryNode("E")),
    BinaryNode("C", None, BinaryNode("F")),
)
print("".join(preorder(root)), "".join(inorder(root)))
# ABDECF DBEACF
print("".join(postorder(root)), "".join(level_order(root)))
# DEBFCA ABCDEF

bst: BinarySearchTree[int] = BinarySearchTree()
for n in [60, 75, 66, 85, 42, 14, 73, 72, 2, 54]:
    bst.insert(n)
print(bst.to_list())
# [2, 14, 42, 54, 60, 66, 72, 73, 75, 85]
print(
    bst.contains(73),
    bst.contains(70),
    bst.minimum(),
    bst.maximum(),
)
# True False 2 85
bst.remove(60)
print(bst.root.value if bst.root else None, preorder(bst.root))
# 66 [66, 42, 14, 2, 54, 75, 73, 72, 85]

avl: AVLTree[int] = AVLTree()
for n in [4, 59, 54, 8, 9, 52, 48, 43, 22, 41, 40, 55]:
    avl.insert(n)
print(avl.rotations[:4])
# ['double left at 4', 'left at 4', 'double right at 54',
#  'right at 52']
print(avl.rotations[4:])
# ['right at 54', 'double right at 43', 'double left at 9',
#  'left at 48']
print(avl.preorder(), avl.height())
# [41, 9, 8, 4, 22, 40, 54, 48, 43, 52, 59, 55] 4
