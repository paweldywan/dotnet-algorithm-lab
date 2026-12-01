using AlgorithmicProblems.LinkedLists;

namespace AlgorithmicProblems.Tests;

public class LinkedListAlgorithmsTests
{
    [Fact]
    public void Reverse_ReversesLinksInPlace()
    {
        var first = new ListNode<int>(1);
        var second = new ListNode<int>(2);
        var third = new ListNode<int>(3);
        first.Next = second;
        second.Next = third;

        var reversed = LinkedListAlgorithms.Reverse(first);

        Assert.Same(third, reversed);
        Assert.Same(second, reversed!.Next);
        Assert.Same(first, reversed.Next!.Next);
        Assert.Null(first.Next);
    }

    [Fact]
    public void Reverse_HandlesEmptyAndSingleNodeLists()
    {
        Assert.Null(LinkedListAlgorithms.Reverse<int>(null));

        var only = new ListNode<int>(42);
        Assert.Same(only, LinkedListAlgorithms.Reverse(only));
    }
}
