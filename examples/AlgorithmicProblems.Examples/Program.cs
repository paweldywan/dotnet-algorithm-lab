using AlgorithmicProblems.Arrays;
using AlgorithmicProblems.DynamicProgramming;
using AlgorithmicProblems.Graphs;
using AlgorithmicProblems.Intervals;
using AlgorithmicProblems.LinkedLists;
using AlgorithmicProblems.Stacks;

var pair = ArrayAlgorithms.TwoSum([2, 7, 11, 15], 9);
Console.WriteLine($"Two Sum indices: {pair?.FirstIndex}, {pair?.SecondIndex}");

Console.WriteLine(
    $"Longest unique substring: {ArrayAlgorithms.LongestSubstringWithoutRepeatingCharacters("abrkaabcdefghijjxxx")}");
Console.WriteLine($"Are anagrams: {ArrayAlgorithms.AreAnagrams("listen", "silent")}");
Console.WriteLine($"Valid brackets: {StackAlgorithms.HasValidBrackets("([]{})")}");
Console.WriteLine($"Binary search index: {ArrayAlgorithms.BinarySearch([1, 3, 5, 7, 9], 7)}");

var merged = IntervalAlgorithms.MergeOverlapping(
    [new Interval(1, 3), new Interval(2, 6), new Interval(8, 10)]);
Console.WriteLine($"Merged intervals: {string.Join(", ", merged)}");

var head = new ListNode<int>(1) { Next = new ListNode<int>(2) { Next = new ListNode<int>(3) } };
var reversed = LinkedListAlgorithms.Reverse(head);
Console.WriteLine($"Reversed list: {string.Join(" -> ", Enumerate(reversed))}");

Console.WriteLine($"Minimum coins for 11: {DynamicProgrammingAlgorithms.MinimumCoinCount([1, 2, 5], 11)}");

IReadOnlyDictionary<string, IReadOnlyCollection<string>> graph =
    new Dictionary<string, IReadOnlyCollection<string>>
    {
        ["start"] = ["left", "right"],
        ["left"] = ["finish"],
        ["right"] = ["finish"],
        ["finish"] = []
    };
Console.WriteLine($"Shortest path length: {GraphAlgorithms.ShortestPathLength(graph, "start", "finish")}");

static IEnumerable<T> Enumerate<T>(ListNode<T>? node)
{
    while (node is not null)
    {
        yield return node.Value;
        node = node.Next;
    }
}
