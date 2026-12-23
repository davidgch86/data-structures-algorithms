namespace Dsa.Chapter09.Solutions;

public record Pet(
    int Id,
    string Name,
    string Species,
    string Owner
);

public static class Challenges
{
    /// <summary>Challenge 1: find a pet by name.</summary>
    public static Pet? FindByName(
        SinglyLinkedList<Pet> pets,
        string name
    ) => pets.FirstOrDefault(pet => pet.Name == name);
    /// <summary>
    /// Challenge 1: position of the first pet that belongs to
    /// owner, or -1.
    /// </summary>
    public static int PositionOfOwner(
        SinglyLinkedList<Pet> pets,
        string owner
    )
    {
        var index = 0;
        foreach (var pet in pets)
        {
            if (pet.Owner == owner)
                return index;
            index++;
        }
        return -1;
    }
    /// <summary>
    /// Challenge 1: new list sorted by id (insertion into a
    /// sorted list, O(n^2)).
    /// </summary>
    public static SinglyLinkedList<Pet> SortedById(
        SinglyLinkedList<Pet> pets,
        bool descending = false
    )
    {
        var result = new SinglyLinkedList<Pet>();
        foreach (var pet in pets)
        {
            var index = 0;
            foreach (var other in result)
            {
                var goesBefore = descending
                    ? pet.Id > other.Id
                    : pet.Id < other.Id;
                if (goesBefore)
                    break;
                index++;
            }
            result.Insert(index, pet);
        }
        return result;
    }
    /// <summary>
    /// Floyd's tortoise and hare. O(n) time, O(1) memory.
    /// </summary>
    public static bool HasCycle<T>(Node<T>? head)
    {
        Node<T>? slow = head,
            fast = head;
        while (fast?.Next is not null)
        {
            // one step
            slow = slow!.Next;
            // two steps
            fast = fast.Next.Next;
            if (slow == fast)
                return true;
        }
        return false;
    }
    /// <summary>
    /// Challenge 3: console menu over a list. input/output can
    /// be replaced in tests.
    /// </summary>
    public static void RunMenu(
        TextReader input,
        TextWriter output
    )
    {
        var items = new SinglyLinkedList<string>();
        while (true)
        {
            output.WriteLine(
                "1) Add  2) Search  3) Remove  "
                    + "4) Count  5) Show  0) Exit"
            );
            output.Write("Option: ");
            switch (input.ReadLine()?.Trim())
            {
                case "1":
                    output.Write("Value: ");
                    items.AddLast(input.ReadLine() ?? "");
                    break;
                case "2":
                    output.Write("Value: ");
                    string value = input.ReadLine() ?? "";
                    output.WriteLine(
                        $"Position: {items.IndexOf(value)}"
                    );
                    break;
                case "3":
                    output.Write("Value: ");
                    output.WriteLine(
                        items.Remove(input.ReadLine() ?? "")
                            ? "Removed"
                            : "Not found"
                    );
                    break;
                case "4":
                    output.WriteLine($"Count: {items.Count}");
                    break;
                case "5":
                    output.WriteLine(items);
                    break;
                case "0" or null:
                    output.WriteLine("Bye!");
                    return;
                default:
                    output.WriteLine("Invalid option");
                    break;
            }
        }
    }
}
