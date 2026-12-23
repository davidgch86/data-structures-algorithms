using Dsa.Chapter14.Solutions;

namespace Dsa.Chapter14.Tests;

public class SolutionsTests
{
    private static BinaryNode<int>? Build(params int[] values)
    {
        var tree = new BinarySearchTree<int>();
        foreach (int v in values)
            tree.Insert(v);
        return tree.Root;
    }

    private static readonly int[] Sequence =
    [
        60,
        75,
        66,
        85,
        42,
        14,
        73,
        72,
        2,
        54,
    ];
    private static readonly int[] Extra =
    [
        10,
        20,
        6,
        4,
        3,
        15,
        5,
        18,
        12,
    ];

    [Fact]
    public void Section1Works()
    {
        var family = new TreeNode<string>(
            "Rosa",
            new("Ana", new("Luis"), new("Sofía")),
            new("Carlos")
        );
        Assert.Equal(3, Section1.CountLeaves(family));
        Assert.Equal(1, Section1.LevelOf(family, "Rosa"));
        Assert.Equal(3, Section1.LevelOf(family, "Sofía"));
        Assert.Equal(0, Section1.LevelOf(family, "Pedro"));
    }

    [Fact]
    public void Section2Works()
    {
        var root = Build(Extra);
        Assert.Equal(
            [10, 6, 4, 3, 5, 20, 15, 12, 18],
            Section2.PreorderIterative(root)
        );
        Assert.Equal(
            BinaryTree.Preorder(root),
            Section2.PreorderIterative(root)
        );
        Assert.Equal(4, Section2.HeightIterative(root));
        Assert.Equal(0, Section2.HeightIterative<int>(null));
    }

    [Fact]
    public void Section3Works()
    {
        var root = Build(Sequence);
        Assert.Equal(72, Section3.ClosestValue(root, 70));
        Assert.Equal(54, Section3.ClosestValue(root, 50));
        Assert.Equal(66, Section3.ClosestValue(root, 66));
        // 42 and 54 are equally close to 48
        Assert.Equal(42, Section3.ClosestValue(root, 48));
        for (int target = -5; target < 95; target++)
            Assert.Equal(
                Sequence
                    .OrderBy(v => Math.Abs(v - target))
                    .ThenBy(v => v)
                    .First(),
                Section3.ClosestValue(root, target)
            );
        Assert.Throws<ArgumentException>(() =>
            Section3.ClosestValue(null, 1)
        );
        Assert.Equal(73, Section3.ParentOf(root, 72));
        Assert.Equal(60, Section3.ParentOf(root, 42));
        Assert.Null(Section3.ParentOf(root, 60));
        Assert.Null(Section3.ParentOf(root, 61));
    }

    [Fact]
    public void Section4Works()
    {
        var root = Build(Sequence);
        Assert.True(Section4.IsBst(root));
        Assert.False(
            Section4.IsBst(
                new BinaryNode<int>(10, new(5, null, new(12)))
            )
        );
        Assert.Equal(66, Section4.Floor(root, 70));
        Assert.Null(Section4.Floor(root, 1));
    }

    [Fact]
    public void Section5Works()
    {
        Assert.True(
            Section5.IsAvl(
                Challenges.BalancedFromSorted([
                    .. Enumerable.Range(0, 20),
                ])
            )
        );
        Assert.False(Section5.IsAvl(Build(1, 2, 3)));
        Assert.Equal(
            [0, 1, 2, 4, 7, 12, 20],
            Enumerable.Range(0, 7).Select(Section5.MinAvlNodes)
        );
    }

    [Fact]
    public void ChallengesWork()
    {
        var root = Build(Sequence);
        Assert.Equal(
            42,
            Challenges.LowestCommonAncestor(root, 2, 54)
        );
        Assert.Equal(
            75,
            Challenges.LowestCommonAncestor(root, 72, 85)
        );
        Assert.Equal(
            60,
            Challenges.LowestCommonAncestor(root, 14, 85)
        );
        var balanced = Challenges.BalancedFromSorted([
            .. Enumerable.Range(0, 15),
        ]);
        Assert.Equal(
            Enumerable.Range(0, 15),
            BinaryTree.Inorder(balanced)
        );
        Assert.Equal(4, BinaryTree.Height(balanced));
        Challenges.Mirror(balanced);
        Assert.Equal(
            Enumerable.Range(0, 15).Reverse(),
            BinaryTree.Inorder(balanced)
        );
    }
}
