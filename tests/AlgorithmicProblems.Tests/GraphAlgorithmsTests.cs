using AlgorithmicProblems.Graphs;

namespace AlgorithmicProblems.Tests;

public class GraphAlgorithmsTests
{
    [Fact]
    public void ShortestPathLength_UsesBreadthFirstSearch()
    {
        IReadOnlyDictionary<string, IReadOnlyCollection<string>> graph =
            new Dictionary<string, IReadOnlyCollection<string>>
            {
                ["A"] = ["B", "C"],
                ["B"] = ["D"],
                ["C"] = ["D"],
                ["D"] = []
            };

        Assert.Equal(2, GraphAlgorithms.ShortestPathLength(graph, "A", "D"));
        Assert.Equal(0, GraphAlgorithms.ShortestPathLength(graph, "A", "A"));
    }

    [Fact]
    public void ShortestPathLength_ReturnsMinusOneForUnknownOrUnreachableVertices()
    {
        IReadOnlyDictionary<int, IReadOnlyCollection<int>> graph =
            new Dictionary<int, IReadOnlyCollection<int>>
            {
                [1] = [2],
                [2] = [],
                [3] = []
            };

        Assert.Equal(-1, GraphAlgorithms.ShortestPathLength(graph, 1, 3));
        Assert.Equal(-1, GraphAlgorithms.ShortestPathLength(graph, 1, 99));
    }
}
