// Usage examples shown in chapter 9.
// Run from the csharp/ folder:  dotnet run --project
// examples/Chapter09.Examples
using Dsa.Chapter09;

// Section 9.2: nodes by hand
var c = new Node<string>("fridge");
var b = new Node<string>("sofa", c);
var a = new Node<string>("door", b);
Console.WriteLine(a.Next!.Next!.Data); // fridge

// Section 9.3: a list that feels like a real list
SinglyLinkedList<string> pets = ["pirate", "spotty"];
Console.WriteLine(pets.Count); // 2
Console.WriteLine(pets.Contains("pirate")); // True
Console.WriteLine(pets[1]); // spotty

// Section 9.6: the built-in alternative
var line = new LinkedList<string>(["Ana", "Luis"]);
line.AddFirst("Sofía"); // O(1)
line.RemoveFirst(); // O(1)
Console.WriteLine(string.Join(", ", line)); // Ana, Luis
