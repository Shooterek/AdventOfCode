namespace AoE2026.Utils;

public class CircularLinkedListNode<T>
{
    public CircularLinkedListNode(T value)
    {
        Value = value;
        Next = this;
        Previous = this;
    }

    public T Value { get; set; }
    public CircularLinkedListNode<T> Next { get; set; }
    public CircularLinkedListNode<T> Previous { get; set; }
}
