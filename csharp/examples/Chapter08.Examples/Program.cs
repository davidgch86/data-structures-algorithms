// Usage snippets that appear in chapter 8 of the book.
using Dsa.Chapter08;

var fixedList = new FixedList<string>(3);
var dynamic = new DynamicArray<string>();
foreach (string name in new[] { "Ana", "Luis", "Sofía" })
{
    fixedList.Add(name);
    dynamic.Add(name);
}
Console.WriteLine(
    $"{Describe(fixedList)} | {Describe(dynamic)}"
);
// Ana, Luis, Sofía | Ana, Luis, Sofía
Console.WriteLine(fixedList.IsFull);
// True

var numbers = new DynamicArray<int>();
for (int i = 0; i < 1000; i++)
    numbers.Add(i);
Console.WriteLine($"{numbers.Capacity} {numbers.Copies}");
// 1024 1023

var half = new Fraction(1, 2);
var third = new Fraction(1, 3);
Console.WriteLine($"{half + third} {half * third}");
// 5/6 1/6
Console.WriteLine(
    $"{new Fraction(2, 4) == half} {new Fraction(3, -6)}"
);
// True -1/2

// Works with ANY implementation of the list ADT.
static string Describe(IListAdt<string> items) =>
    string.Join(
        ", ",
        Enumerable.Range(0, items.Size).Select(items.Get)
    );
