namespace Dsa.Chapter09.Tests;

public class ExercisesTests
{
    [Fact]
    public void AreEqual()
    {
        Assert.True(Exercises.AreEqual<int>([1, 2], [1, 2]));
        Assert.False(Exercises.AreEqual<int>([1, 2], [2, 1]));
        Assert.False(Exercises.AreEqual<int>([1], [1, 2]));
    }

    [Fact]
    public void RemoveDuplicates() =>
        Assert.Equal(
            [1, 3, 4, 5, 6, 7],
            Exercises.RemoveDuplicates<int>([
                1,
                3,
                4,
                5,
                6,
                7,
                1,
            ])
        );

    [Fact]
    public void RecursiveSum()
    {
        SinglyLinkedList<int> items = [1, 2, 6];
        Assert.Equal(9, Exercises.RecursiveSum(items.Head));
        Assert.Equal(0, Exercises.RecursiveSum(null));
    }

    [Fact]
    public void MergeSorted() =>
        Assert.Equal(
            [1, 2, 3, 5, 6, 6, 7],
            Exercises.MergeSorted([1, 2, 6], [3, 5, 6, 7])
        );

    [Theory]
    [InlineData(7, 3, 4)]
    [InlineData(1, 5, 1)]
    [InlineData(5, 2, 3)]
    public void Josephus(int n, int k, int survivor) =>
        Assert.Equal(survivor, Exercises.Josephus(n, k));

    [Fact]
    public void JosephusRejectsKZero() =>
        Assert.Throws<ArgumentOutOfRangeException>(
            () => Exercises.Josephus(5, 0)
        );
}
