// Usage snippets that appear in chapter 5 of the book.
using Dsa.Chapter03;
using Dsa.Chapter05;

Console.WriteLine(
    DivideAndConquer.MaxValue([3, 8, 1, 9, 4, 7])
);
// 9

int[] primes = [2, 3, 5, 7, 11, 13, 17, 19, 23, 29];
Console.WriteLine(DivideAndConquer.BinarySearch(primes, 19));
// 7
Console.WriteLine(DivideAndConquer.BinarySearch(primes, 20));
// -1

Console.WriteLine(DivideAndConquer.FastPower(2, 10));
// 1024
Console.WriteLine(DivideAndConquer.FastPower(3, 13));
// 1594323

var moves = DivideAndConquer.Hanoi(2, "A", "C", "B");
Console.WriteLine(
    string.Join(", ", moves.Select(m => $"{m.From}->{m.To}"))
);
// A->B, A->C, B->C
Console.WriteLine(
    DivideAndConquer.Hanoi(10, "A", "C", "B").Count
);
// 1023

Console.WriteLine(
    string.Join(
        ", ",
        DivideAndConquer.Merge([1, 4, 9], [2, 3, 10])
    )
);
// 1, 2, 3, 4, 9, 10
Console.WriteLine(
    string.Join(
        ", ",
        DivideAndConquer.MergeSort([45, 12, 30, 8, 51, 27, 19])
    )
);
// 8, 12, 19, 27, 30, 45, 51

Console.WriteLine(Recursion.FibonacciCalls(30));
// 2692537

int[] sales = [3, -5, 6, -2, 4, 1, -7, 2, -1];
Console.WriteLine(DivideAndConquer.MaxSubarray(sales));
// 9
