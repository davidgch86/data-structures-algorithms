namespace Dsa.Chapter10.Tests;

public class StacksQueuesTests
{
    [Fact]
    public void StacksAreLifo()
    {
        foreach (
            IStack<int> stack in new IStack<int>[]
            {
                new ArrayStack<int>(100),
                new LinkedStack<int>(),
            }
        )
        {
            Assert.True(stack.IsEmpty);
            for (int i = 0; i < 10; i++)
                stack.Push(i);
            Assert.Equal(9, stack.Peek());
            Assert.Equal(10, stack.Size);
            Assert.Equal(
                Enumerable.Range(0, 10).Reverse(),
                Enumerable
                    .Range(0, 10)
                    .Select(_ => stack.Pop())
                    .ToList()
            );
            Assert.Throws<InvalidOperationException>(() =>
                stack.Pop()
            );
            Assert.Throws<InvalidOperationException>(() =>
                stack.Peek()
            );
        }
        var full = new ArrayStack<string>(1);
        full.Push("x");
        Assert.Throws<InvalidOperationException>(() =>
            full.Push("y")
        );
    }

    [Fact]
    public void QueuesAreFifoAgainstAModel()
    {
        var rng = new Random(1);
        var linked = new LinkedQueue<int>();
        var ring = new CircularQueue<int>(5);
        var model = new List<int>();
        for (int step = 0; step < 500; step++)
        {
            if (
                model.Count > 0
                && (model.Count == 5 || rng.NextDouble() < 0.5)
            )
            {
                Assert.Equal(model[0], linked.Dequeue());
                Assert.Equal(model[0], ring.Dequeue());
                model.RemoveAt(0);
            }
            else
            {
                int value = rng.Next(100);
                linked.Enqueue(value);
                ring.Enqueue(value);
                model.Add(value);
            }
            Assert.Equal(model.Count, linked.Size);
            Assert.Equal(model.Count, ring.Size);
        }
        Assert.Throws<InvalidOperationException>(() =>
            new LinkedQueue<int>().Dequeue()
        );
    }

    [Fact]
    public void JobQueueKeepsArrivalOrderForTies()
    {
        var queue = new JobQueue();
        foreach (
            var (name, priority) in new[]
            {
                ("a", 1),
                ("b", 5),
                ("c", 1),
                ("d", 5),
            }
        )
            queue.Enqueue(new Job(name, priority));
        Assert.Equal(["b", "d", "a", "c"], queue.Names);
        Assert.Equal("b", queue.Dequeue().Name);
    }

    [Theory]
    [InlineData("", true)]
    [InlineData("()[]{}", true)]
    [InlineData("([{}])", true)]
    [InlineData("(]", false)]
    [InlineData("((", false)]
    [InlineData("))", false)]
    public void IsBalanced(string text, bool expected) =>
        Assert.Equal(expected, Applications.IsBalanced(text));

    [Fact]
    public void PostfixAndShortestPath()
    {
        Assert.Equal(
            9,
            Applications.EvaluatePostfix("7 2 3 * + 4 -")
        );
        Assert.Equal(
            2.5,
            Applications.EvaluatePostfix("10 4 /")
        );
        Assert.Throws<ArgumentException>(() =>
            Applications.EvaluatePostfix("1 2")
        );
        Assert.Equal(1, Applications.ShortestPath(["SE"]));
        Assert.Equal(-1, Applications.ShortestPath(["S#E"]));
        Assert.Equal(
            4,
            Applications.ShortestPath(["S..", ".#.", "..E"])
        );
    }
}
