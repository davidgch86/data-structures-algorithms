// Usage snippets that appear in chapter 1 of the book.
using Dsa.Chapter01;

string name = "Ana";
int age = 31;
double height = 1.68;
bool isStudent = true;
Console.WriteLine($"{name} is {age} years old");
// Ana is 31 years old

Console.WriteLine(Basics.Average([4, 8, 9])); // 7
Console.WriteLine(Basics.GradeLabel(75)); // pass

List<string> guests = ["Ana", "Luis"];
guests.Add("Sofía");
var ages = new Dictionary<string, int>
{
    ["Ana"] = 31,
    ["Luis"] = 28,
};
ages["Sofía"] = 25;
Console.WriteLine($"{guests.Count} {ages["Luis"]}"); // 3 28
Console.WriteLine(guests.Contains("Luis")); // True

Console.WriteLine(
    CollectionsTour.WordFrequencies("to be or not to be")["be"]
);
// 2

IShape[] shapes = [new Rectangle(2, 3), new Rectangle(1, 1)];
Console.WriteLine(Shapes.TotalArea(shapes)); // 7
Console.WriteLine(Math.Round(new Circle(1).Area(), 2)); // 3.14
Console.WriteLine(new Pair<string, int>("Ana", 31).Swap());
// Pair { First = 31, Second = Ana }

foreach (int n in Sequences.EvenNumbers(6))
    Console.Write($"{n} ");
// 0 2 4 6
Console.WriteLine();

_ = (height, isStudent); // declared only to show the types
