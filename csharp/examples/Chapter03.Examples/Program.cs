// Usage snippets that appear in chapter 3 of the book.
using Dsa.Chapter03;

Console.WriteLine(Recursion.Factorial(5));
// 120

var (result, lines) = Recursion.FactorialTrace(4);
foreach (string line in lines)
    Console.WriteLine(line);

Console.WriteLine(Recursion.IsPalindrome("Anilina"));
// True
Console.WriteLine(
    Recursion.SumDigitsInText("Buenas1Noches4@^&*(7@#$8")
);
// 20
Console.WriteLine(Recursion.ReverseNumber(1234));
// 4321
Console.WriteLine(Recursion.RussianMultiply(13, 21));
// 273

foreach (int n in new[] { 10, 20, 30 })
    Console.WriteLine(
        $"{n} {Recursion.Fibonacci(n)} "
            + $"{Recursion.FibonacciCalls(n)}"
    );
// 10 55 177
// 20 6765 21891
// 30 832040 2692537
