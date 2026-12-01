namespace AlgorithmicProblems.LinkedLists;

public static class LinkedListAlgorithms
{
    public static ListNode<T>? Reverse<T>(ListNode<T>? head)
    {
        ListNode<T>? previous = null;
        var current = head;

        while (current is not null)
        {
            var next = current.Next;
            current.Next = previous;
            previous = current;
            current = next;
        }

        return previous;
    }
}
