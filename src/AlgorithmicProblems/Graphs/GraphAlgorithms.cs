namespace AlgorithmicProblems.Graphs;

public static class GraphAlgorithms
{
    public static int ShortestPathLength<T>(
        IReadOnlyDictionary<T, IReadOnlyCollection<T>> adjacencyList,
        T start,
        T target)
        where T : notnull
    {
        ArgumentNullException.ThrowIfNull(adjacencyList);

        if (!adjacencyList.ContainsKey(start) || !adjacencyList.ContainsKey(target))
        {
            return -1;
        }

        var distances = new Dictionary<T, int> { [start] = 0 };
        var queue = new Queue<T>();
        queue.Enqueue(start);

        while (queue.TryDequeue(out var current))
        {
            if (EqualityComparer<T>.Default.Equals(current, target))
            {
                return distances[current];
            }

            foreach (var neighbor in adjacencyList[current])
            {
                if (distances.TryAdd(neighbor, distances[current] + 1))
                {
                    queue.Enqueue(neighbor);
                }
            }
        }

        return -1;
    }
}
