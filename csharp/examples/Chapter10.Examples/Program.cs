// Usage snippets that appear in chapter 10 of the book.
using Dsa.Chapter10;

var plates = new LinkedStack<string>();
foreach (string plate in new[] { "blue", "red", "green" })
    plates.Push(plate);
Console.WriteLine(
    $"{plates.Pop()} {plates.Peek()} {plates.Size}"
);
// green red 2

var small = new ArrayStack<int>(2);
small.Push(1);
small.Push(2);
Console.WriteLine(small.IsFull);
// True

Console.WriteLine(
    $"{Applications.IsBalanced("f(a[0], {b: 1})")} "
        + $"{Applications.IsBalanced("(]")}"
);
// True False
Console.WriteLine(Applications.EvaluatePostfix("3 4 + 2 *"));
// 14

var line = new LinkedQueue<string>();
foreach (string person in new[] { "Ana", "Luis", "Sofía" })
    line.Enqueue(person);
Console.WriteLine($"{line.Dequeue()} {line.Size}");
// Ana 2

var ring = new CircularQueue<int>(3);
foreach (int n in new[] { 1, 2, 3 })
    ring.Enqueue(n);
ring.Dequeue();
// reuses the slot freed at the start
ring.Enqueue(4);
Console.WriteLine(
    string.Join(
        ", ",
        Enumerable.Range(0, 3).Select(_ => ring.Dequeue())
    )
);
// 2, 3, 4

var jobs = new JobQueue();
foreach (
    var (name, priority) in new[]
    {
        ("T1", 3),
        ("T2", 100),
        ("T3", 99),
        ("T4", 3),
        ("T5", 1000),
    }
)
    jobs.Enqueue(new Job(name, priority));
Console.WriteLine(string.Join(", ", jobs.Names));
// T5, T2, T3, T1, T4

string[] maze = ["S.#.....", ".##.###.", "......#E"];
Console.WriteLine(Applications.ShortestPath(maze));
// 13
