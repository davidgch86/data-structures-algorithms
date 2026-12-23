using Dsa.Chapter10.Solutions;

namespace Dsa.Chapter10.Tests;

public class SolutionsTests
{
    // values[0] ends on top
    private static LinkedStack<int> StackOf(params int[] values)
    {
        var stack = new LinkedStack<int>();
        for (int i = values.Length - 1; i >= 0; i--)
            stack.Push(values[i]);
        return stack;
    }

    private static List<int> Contents(LinkedStack<int> stack)
    {
        var items = new List<int>();
        while (!stack.IsEmpty)
            items.Add(stack.Pop());
        return items;
    }

    [Fact]
    public void Section1Works()
    {
        Assert.Equal("kcats", Section1.ReverseText("stack"));
        Assert.Equal(
            ["0", "1", "101", "1010"],
            new[] { 0, 1, 5, 10 }.Select(Section1.ToBinary)
        );
    }

    [Fact]
    public void InfixToPostfixAndEditor()
    {
        Assert.Equal(
            "3 4 2 * +",
            Section2.InfixToPostfix("3 + 4 * 2")
        );
        Assert.Equal(
            "3 4 + 2 *",
            Section2.InfixToPostfix("( 3 + 4 ) * 2")
        );
        Assert.Equal(
            "8 3 - 2 -",
            Section2.InfixToPostfix("8 - 3 - 2")
        );
        Assert.Equal(
            3,
            Applications.EvaluatePostfix(
                Section2.InfixToPostfix(
                    "( 1 + 2 ) * ( 3 + 4 ) / 7"
                )
            )
        );
        var editor = new TextEditor();
        editor.Type("Hello");
        editor.Type(" world");
        editor.Undo();
        Assert.Equal("Hello", editor.Text);
        editor.Redo();
        Assert.Equal("Hello world", editor.Text);
        editor.Undo();
        editor.Type("!");
        editor.Redo();
        Assert.Equal("Hello!", editor.Text);
    }

    [Fact]
    public void MatchingFromTopAndReverseStack()
    {
        var a = StackOf(4, 8, 1, 6);
        var b = StackOf(4, 8, 6);
        Assert.Equal(2, Section3.MatchingFromTop(a, b));
        Assert.Equal(2, Section3.MatchingFromTop(b, a));
        Assert.Equal(
            0,
            Section3.MatchingFromTop(new LinkedStack<int>(), b)
        );
        Assert.Equal(
            0,
            Section3.MatchingFromTop(StackOf(1), b)
        );
        Assert.Equal(
            4,
            Section3.MatchingFromTop(a, StackOf(4, 8, 1, 6))
        );
        Assert.Equal([4, 8, 1, 6], Contents(a));
        Assert.Equal([4, 8, 6], Contents(b));
        var d = StackOf(1, 2, 3, 4);
        Section3.ReverseStack(d);
        Assert.Equal([4, 3, 2, 1], Contents(d));
    }

    [Fact]
    public void QueueSolutions()
    {
        Assert.Equal(
            "Sofía",
            Section4.HotPotato(
                [
                    "Ana",
                    "Luis",
                    "Sofía",
                    "Pedro",
                    "Marta",
                    "Juan",
                ],
                7
            )
        );
        var recent = new RecentMessages(3);
        foreach (
            string message in new[] { "a", "b", "c", "d", "e" }
        )
            recent.Add(message);
        Assert.Equal(["c", "d", "e"], recent.All());
        Assert.Equal(["c", "d", "e"], recent.All());
    }

    [Fact]
    public void PrioritySolutions()
    {
        Job[] jobs =
        [
            new("T1", 3),
            new("T2", 100),
            new("T3", 99),
            new("T4", 3),
            new("T5", 1000),
        ];
        Assert.Equal(
            ["T5", "T2", "T3", "T1", "T4"],
            Section5.ProcessInOrder(jobs)
        );
        var low = new LowestFirstQueue();
        foreach (Job job in jobs)
            low.Enqueue(job);
        Assert.Equal(
            ["T1", "T4", "T3", "T2", "T5"],
            Enumerable
                .Range(0, 5)
                .Select(_ => low.Dequeue().Name)
                .ToList()
        );
    }

    [Fact]
    public void ShortestRoute()
    {
        var route = Section6.ShortestRoute([
            "S.#.....",
            ".##.###.",
            "......#E",
        ]);
        Assert.Equal((0, 0), route[0]);
        Assert.Equal((2, 7), route[^1]);
        Assert.Equal(14, route.Count);
        Assert.Empty(Section6.ShortestRoute(["S#E"]));
    }

    [Fact]
    public void ChallengesWork()
    {
        var queue = new QueueWithTwoStacks<int>();
        for (int i = 0; i < 5; i++)
            queue.Enqueue(i);
        Assert.Equal(0, queue.Dequeue());
        queue.Enqueue(5);
        Assert.Equal(
            [1, 2, 3, 4, 5],
            Enumerable
                .Range(0, 5)
                .Select(_ => queue.Dequeue())
                .ToList()
        );
        var mins = new MinStack();
        foreach (int value in new[] { 5, 3, 7, 3, 1 })
            mins.Push(value);
        Assert.Equal(1, mins.Min());
        mins.Pop();
        Assert.Equal(3, mins.Min());
        var original = StackOf(1, 2, 3);
        var mirror = Challenges.MirrorStack(original);
        Assert.Equal([3, 2, 1], Contents(mirror));
        Assert.Equal([1, 2, 3], Contents(original));
    }

    [Fact]
    public void InvalidInputsAreRejected()
    {
        Assert.Throws<ArgumentOutOfRangeException>(
            () => Section1.ToBinary(-5)
        );
        Assert.Throws<ArgumentException>(
            () => Section2.InfixToPostfix("( 1 + 2")
        );
    }
}
