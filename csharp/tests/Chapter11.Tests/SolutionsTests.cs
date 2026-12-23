using Dsa.Chapter11.Solutions;

namespace Dsa.Chapter11.Tests;

public class SolutionsTests
{
    private static IEnumerable<int[]> RandomLists()
    {
        var rng = new Random(7);
        foreach (int n in new[] { 0, 1, 2, 5, 20, 40 })
            yield return
            [
                .. Enumerable
                    .Range(0, n)
                    .Select(_ => rng.Next(31)),
            ];
    }

    [Fact]
    public void Section1Works()
    {
        Assert.True(
            Section1.IsSorted<int>([])
                && Section1.IsSorted<int>([1, 1, 2])
        );
        Assert.False(Section1.IsSorted<int>([2, 1]));
        Assert.Equal(
            3,
            Section1.CountInversions<int>([2, 4, 1, 3])
        );
        foreach (int[] data in RandomLists())
            Assert.Equal(
                Section1.CountInversions(data),
                ElementarySorts
                    .SinkingSort<int>([.. data])
                    .Moves
            );
    }

    [Fact]
    public void Section2Works()
    {
        foreach (int[] data in RandomLists())
        {
            int[] down = [.. data];
            Section2.SinkingSortDescending(down);
            Assert.Equal(data.OrderDescending(), down);
            int[] items = [.. data];
            Assert.Equal(
                Section1.CountInversions(data),
                Section2.CocktailSort(items).Moves
            );
            Assert.Equal(data.Order(), items);
        }
        int[] turtle = [7, 1, 2, 3, 4, 5, 6];
        Assert.True(
            Section2.CocktailSort<int>([.. turtle]).Comparisons
                < ElementarySorts
                    .ImprovedBubbleSort(turtle)
                    .Comparisons
        );
    }

    [Fact]
    public void Section3Works()
    {
        Assert.Equal(
            [1, 3],
            Section3.SmallestK([9, 3, 7, 1, 5], 2)
        );
        Assert.Equal([2, 4], Section3.SmallestK([4, 2], 5));
        Assert.Equal(
            [3, 1, 4, 1],
            Section3.Ranks<int>([70, 95, 60, 95])
        );
    }

    [Fact]
    public void Section4Works()
    {
        List<int> items = [1, 3, 5];
        Section4.InsertSorted(items, 4);
        Section4.InsertSorted(items, 0);
        Section4.InsertSorted(items, 9);
        Assert.Equal([0, 1, 3, 4, 5, 9], items);
        foreach (int[] data in RandomLists())
        {
            int[] copy = [.. data];
            Section4.BinaryInsertionSort(copy);
            Assert.Equal(data.Order(), copy);
        }
        Assert.True(
            Section4.BinaryInsertionSort<int>([
                .. Enumerable.Range(1, 1024).Reverse(),
            ])
                < 11 * 1024
        );
    }

    [Fact]
    public void Section5Works()
    {
        Assert.Equal(
            (9, 45),
            Section5.BestAndWorst(
                ElementarySorts.InsertionSort,
                10
            )
        );
        Assert.Equal(
            (45, 45),
            Section5.BestAndWorst(
                ElementarySorts.SelectionSort,
                10
            )
        );
        Assert.Equal(
            "counting selection",
            Section5.FewestMoves(200, 1)
        );
    }

    [Fact]
    public void Section6Works()
    {
        Student[] students =
        [
            new("Luis", 80),
            new("Ana", 95),
            new("Bea", 80),
            new("Abel", 80),
        ];
        Assert.Equal(
            ["Ana", "Abel", "Bea", "Luis"],
            Section6
                .ByGradeThenName(students)
                .Select(s => s.Name)
        );
        Assert.Equal(
            ["Ana", "Luis", "Bea", "Abel"],
            Section6
                .ByGradeKeepingOrder(students)
                .Select(s => s.Name)
        );
    }

    [Fact]
    public void ChallengesWork()
    {
        foreach (int[] data in RandomLists())
        {
            int[] a = [.. data],
                b = [.. data];
            Challenges.GnomeSort(a);
            Challenges.OddEvenSort(b);
            Assert.Equal(data.Order(), a);
            Assert.Equal(data.Order(), b);
        }
        Assert.Equal(0, Challenges.MinSwapsToSort([1, 2, 3]));
        Assert.Equal(
            2,
            Challenges.MinSwapsToSort([4, 3, 2, 1])
        );
        Assert.Equal(
            3,
            Challenges.MinSwapsToSort([2, 3, 4, 1])
        );
    }

    [Fact]
    public void SmallestKRejectsNegativeK() =>
        Assert.Throws<ArgumentOutOfRangeException>(
            () => Section3.SmallestK([3, 1, 2], -1)
        );
}
