namespace Dsa.Chapter11.Tests;

public class SortingTests
{
    private sealed record Card(int Rank, string Suit)
        : IComparable<Card>
    {
        public int CompareTo(Card? other) =>
            Rank.CompareTo(other!.Rank);
    }

    public static TheoryData<string> Names =>
        [.. Measure.Sorts.Keys];

    [Theory]
    [MemberData(nameof(Names))]
    public void EveryMethodSorts(string name)
    {
        var rng = new Random(11);
        foreach (int n in new[] { 0, 1, 2, 3, 10, 57 })
        {
            int[] data =
            [
                .. Enumerable
                    .Range(0, n)
                    .Select(_ => rng.Next(21)),
            ];
            int[] items = [.. data];
            Measure.Sorts[name](items);
            Assert.Equal(data.Order(), items);
        }
    }

    [Fact]
    public void StableMethodsKeepTiesInOrder()
    {
        var stable = new Func<IList<Card>, SortStats>[]
        {
            ElementarySorts.BubbleSort,
            ElementarySorts.ImprovedBubbleSort,
            ElementarySorts.SinkingSort,
            ElementarySorts.InsertionSort,
            ElementarySorts.CountingSelectionSort,
        };
        foreach (var sort in stable)
        {
            Card[] cards =
            [
                new(3, "a"),
                new(1, "b"),
                new(3, "c"),
                new(1, "d"),
            ];
            sort(cards);
            Assert.Equal(
                ["b", "d", "a", "c"],
                cards.Select(c => c.Suit)
            );
        }
        Card[] three = [new(2, "a"), new(2, "b"), new(1, "c")];
        ElementarySorts.SelectionSort(three);
        Assert.Equal(
            ["c", "b", "a"],
            three.Select(c => c.Suit)
        );
    }

    [Fact]
    public void CountsMatchTheBook()
    {
        int[] reversed =
        [
            .. Enumerable.Range(1, 100).Reverse(),
        ];
        Assert.Equal(
            [4950, 4950, 4950, 50, 0, 4950],
            Measure.CompareSorts(reversed).Select(m => m.Moves)
        );
        int[] sorted = [.. Enumerable.Range(1, 100)];
        Assert.Equal(
            [4950, 99, 4950, 4950, 4950, 99],
            Measure
                .CompareSorts(sorted)
                .Select(m => m.Comparisons)
        );
    }
}
