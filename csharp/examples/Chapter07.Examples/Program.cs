// Usage snippets that appear in chapter 7 of the book.
using Dsa.Chapter07;
// a fixed seed: the same run every time
var rng = new Random(2026);

double estimate = Probabilistic.EstimatePi(1_000_000, rng);
Console.WriteLine(Math.Abs(estimate - Math.PI) < 0.01);
// True: about 3.14

Console.WriteLine(
    Probabilistic.IsProbablyPrime(2_147_483_647, 20, rng)
);
// True: 2^31 - 1 is prime
Console.WriteLine(Probabilistic.IsProbablyPrime(561, 20, rng));
// False: 561 = 3 * 11 * 17

var (solution, attempts) = Probabilistic.SolveQueens(8, rng);
Console.WriteLine(Probabilistic.IsValidQueens(solution));
// True

int[] ages = [34, 19, 52, 27, 41, 23, 38];
Console.WriteLine(
    Probabilistic.QuickSelect(ages, ages.Length / 2, rng)
);
// 34, the median
