namespace Dsa.Chapter09;

public sealed class Node<T>(T data, Node<T>? next = null)
{
    // what it stores
    public T Data { get; set; } = data;
    // what it points to
    public Node<T>? Next { get; set; } = next;
}
