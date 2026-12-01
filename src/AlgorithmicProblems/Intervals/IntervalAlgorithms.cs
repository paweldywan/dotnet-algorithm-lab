namespace AlgorithmicProblems.Intervals;

public readonly record struct Interval(int Start, int End);

public static class IntervalAlgorithms
{
    public static IReadOnlyList<Interval> MergeOverlapping(IEnumerable<Interval> intervals)
    {
        ArgumentNullException.ThrowIfNull(intervals);

        var sorted = intervals.OrderBy(interval => interval.Start)
            .ThenBy(interval => interval.End)
            .ToArray();

        if (sorted.Length == 0)
        {
            return Array.Empty<Interval>();
        }

        if (sorted.Any(interval => interval.Start > interval.End))
        {
            throw new ArgumentException("An interval's start must not exceed its end.", nameof(intervals));
        }

        var merged = new List<Interval>();
        var current = sorted[0];

        for (var index = 1; index < sorted.Length; index++)
        {
            var next = sorted[index];
            if (next.Start <= current.End)
            {
                current = new Interval(current.Start, Math.Max(current.End, next.End));
            }
            else
            {
                merged.Add(current);
                current = next;
            }
        }

        merged.Add(current);
        return merged;
    }
}
