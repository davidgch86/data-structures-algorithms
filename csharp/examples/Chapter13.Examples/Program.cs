// Usage snippets that appear in chapter 13 of the book.
using Dsa.Chapter13;

string[] pets =
[
    "Firulais",
    "Pirata",
    "Luna",
    "Toby",
    "Canela",
];
Console.WriteLine(
    $"{Searching.LinearSearch(pets, "Pirata")} "
        + $"{Searching.LinearSearch(pets, "Manchado")}"
);
// 1 -1

int[] evens =
[
    .. Enumerable.Range(0, 1_000_000).Select(i => 2 * i),
];
Console.WriteLine(
    $"{Searching.BinarySearch(evens, 1_234_566)} "
        + $"{Searching.BinarySearch(evens, 7)}"
);
// 617283 -1
int[] sorted = [1, 3, 3, 3, 7];
Console.WriteLine(
    $"{Searching.LowerBound(sorted, 3)} "
        + $"{Searching.LowerBound(sorted, 5)}"
);
// 1 4

string[] names = ["Ana", "Luis", "Sofía", "Marta"];
var hashes = names.Select(n => Hashing.PolynomialHash(n, 8));
Console.WriteLine(string.Join(", ", hashes));
// 4, 3, 6, 3

var phones = new HashTable<string, string>();
phones.Put("Ana", "8888-1111");
phones.Put("Luis", "8888-2222");
phones.Put("Ana", "8888-3333");
Console.WriteLine(
    $"{phones.Get("Ana")} {phones.Size} "
        + $"{phones.Contains("Sofía")}"
);
// 8888-3333 2 False

var table = new LinearProbingTable<int, string>(16);
// 3, 19 and 35 all go to slot 3
foreach (int key in new[] { 3, 19, 35 })
    table.Put(key, $"value {key}");
Console.WriteLine($"{table.Get(35)} {table.Probes}");
// value 35 5
