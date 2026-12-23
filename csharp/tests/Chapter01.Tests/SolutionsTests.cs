using Dsa.Chapter01;
using Dsa.Chapter01.Solutions;

namespace Dsa.Chapter01.Tests;

public class SolutionsTests
{
    [Fact]
    public void FizzBuzzUpTo15()
    {
        Assert.Equal(
            [
                "1",
                "2",
                "Fizz",
                "4",
                "Buzz",
                "Fizz",
                "7",
                "8",
                "Fizz",
                "Buzz",
                "11",
                "Fizz",
                "13",
                "14",
                "FizzBuzz",
            ],
            Section3.FizzBuzz(15)
        );
    }

    [Fact]
    public void SumDigits()
    {
        Assert.Equal(19, Section3.SumDigits(4096));
        Assert.Equal(3, Section3.SumDigits(-12));
        Assert.Equal(0, Section3.SumDigits(0));
    }

    [Fact]
    public void MostFrequent()
    {
        Assert.Equal(
            "a",
            Section4.MostFrequent(["a", "b", "b", "a", "c"])
        );
        Assert.Equal(
            "y",
            Section4.MostFrequent(["x", "y", "y"])
        );
        Assert.Throws<ArgumentException>(() =>
            Section4.MostFrequent([])
        );
    }

    [Fact]
    public void DedupeKeepOrder()
    {
        Assert.Equal(
            [3, 1, 2],
            Section4.DedupeKeepOrder([3, 1, 3, 2, 1])
        );
    }

    [Fact]
    public void Invert()
    {
        var inverted = Section4.Invert(
            new Dictionary<string, string>
            {
                ["Ana"] = "B",
                ["Luis"] = "A",
                ["Sofía"] = "B",
            }
        );
        Assert.Equal(["Ana", "Sofía"], inverted["B"]);
        Assert.Equal(["Luis"], inverted["A"]);
    }

    [Fact]
    public void SquareIsAShape()
    {
        Assert.Equal(9, new Square(3).Area());
        Assert.Equal(
            6,
            Shapes.TotalArea([
                new Square(2),
                new Rectangle(1, 2),
            ])
        );
    }

    [Fact]
    public void LastOrDefault()
    {
        Assert.Equal(3, Section5.LastOrDefault([1, 2, 3], 0));
        Assert.Equal(
            "none",
            Section5.LastOrDefault([], "none")
        );
    }

    [Fact]
    public void TallyCounter()
    {
        var counter = new TallyCounter();
        counter.Click();
        counter.Click();
        Assert.Equal(2, counter.Count);
        counter.Reset();
        Assert.Equal(0, counter.Count);
    }

    [Fact]
    public void Squares()
    {
        Assert.Equal([1, 4, 9, 16, 25], Section6.Squares(30));
    }

    [Fact]
    public void Chunked()
    {
        var chunks = Section6
            .Chunked(Enumerable.Range(0, 7), 3)
            .ToList();
        Assert.Equal(3, chunks.Count);
        Assert.Equal([0, 1, 2], chunks[0]);
        Assert.Equal([6], chunks[2]);
        Assert.Empty(Section6.Chunked(Array.Empty<int>(), 2));
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            Section6.Chunked([1], 0)
        );
    }

    [Fact]
    public void ParseAge()
    {
        Assert.Equal(42, Section7.ParseAge(" 42 "));
        Assert.Throws<FormatException>(() =>
            Section7.ParseAge("forty")
        );
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            Section7.ParseAge("-1")
        );
    }

    [Fact]
    public void TransferMovesMoney()
    {
        var ana = new BankAccount("Ana", 100);
        var luis = new BankAccount("Luis");
        Section7.Transfer(ana, luis, 40);
        Assert.Equal((60m, 40m), (ana.Balance, luis.Balance));
    }

    [Fact]
    public void FailedTransferChangesNothing()
    {
        var ana = new BankAccount("Ana", 100);
        var luis = new BankAccount("Luis");
        Assert.Throws<InvalidOperationException>(() =>
            Section7.Transfer(ana, luis, 500)
        );
        Assert.Equal((100m, 0m), (ana.Balance, luis.Balance));
    }
}
