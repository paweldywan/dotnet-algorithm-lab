using AlgorithmicProblems.Intervals;

namespace AlgorithmicProblems.Tests;

public class IntervalAlgorithmsTests
{
    [Fact]
    public void MergeOverlapping_SortsAndMergesIntervals()
    {
        Interval[] input = [new(8, 10), new(1, 3), new(2, 6), new(15, 18)];

        var result = IntervalAlgorithms.MergeOverlapping(input);

        Assert.Equal([new Interval(1, 6), new Interval(8, 10), new Interval(15, 18)], result);
        Assert.Equal(new Interval(8, 10), input[0]);
    }

    [Fact]
    public void MergeOverlapping_MergesSharedEndpointsAndHandlesEmptyInput()
    {
        Assert.Equal(
            [new Interval(1, 4)],
            IntervalAlgorithms.MergeOverlapping([new(1, 2), new(2, 4)]));
        Assert.Empty(IntervalAlgorithms.MergeOverlapping([]));
    }

    [Fact]
    public void MergeOverlapping_RejectsReversedInterval()
    {
        Assert.Throws<ArgumentException>(() =>
            IntervalAlgorithms.MergeOverlapping([new Interval(5, 2)]));
    }
}
