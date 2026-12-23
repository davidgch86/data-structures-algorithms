using Dsa.Chapter01;

namespace Dsa.Chapter01.Tests;

public class EssentialsTests
{
    [Fact]
    public void WordFrequenciesIgnoresCase()
    {
        var counts = CollectionsTour.WordFrequencies(
            "the cat and The dog"
        );
        Assert.Equal(2, counts["the"]);
        Assert.Equal(4, counts.Count);
    }

    [Fact]
    public void UniqueSortedRemovesDuplicates()
    {
        Assert.Equal(
            ["apple", "pear"],
            CollectionsTour.UniqueSorted([
                "pear",
                "apple",
                "pear",
            ])
        );
    }

    [Fact]
    public void TotalAreaAddsEveryShape()
    {
        IShape[] shapes = [new Rectangle(2, 3), new Circle(1)];
        Assert.Equal(
            6 + Math.PI,
            Shapes.TotalArea(shapes),
            precision: 10
        );
    }

    [Fact]
    public void PairSwap()
    {
        Assert.Equal(
            new Pair<int, string>(31, "Ana"),
            new Pair<string, int>("Ana", 31).Swap()
        );
    }

    [Fact]
    public void EvenNumbersIsLazy()
    {
        using var numbers = Sequences
            .EvenNumbers(6)
            .GetEnumerator();
        Assert.True(numbers.MoveNext());
        Assert.Equal(0, numbers.Current);
        Assert.Equal([0, 2, 4, 6], Sequences.EvenNumbers(6));
    }

    [Fact]
    public void BankAccountRules()
    {
        var account = new BankAccount("Ana", 100);
        account.Deposit(50);
        account.Withdraw(30);
        Assert.Equal(120m, account.Balance);
        Assert.Throws<InvalidOperationException>(() =>
            account.Withdraw(500)
        );
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            account.Deposit(0)
        );
        Assert.Equal(120m, account.Balance);
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            new BankAccount("Luis", -100)
        );
    }
}
