using AlgorithmicProblems.DynamicProgramming;

namespace AlgorithmicProblems.Tests;

public class DynamicProgrammingAlgorithmsTests
{
    [Theory]
    [InlineData(11, 3)]
    [InlineData(0, 0)]
    public void MinimumCoinCount_ReturnsOptimalCountOrUnreachable(
        int amount,
        int expected)
    {
        Assert.Equal(expected, DynamicProgrammingAlgorithms.MinimumCoinCount([1, 2, 5], amount));
    }

    [Fact]
    public void MinimumCoinCount_ReturnsMinusOneWhenAmountCannotBeMade()
    {
        Assert.Equal(-1, DynamicProgrammingAlgorithms.MinimumCoinCount([2, 4], 3));
    }

    [Fact]
    public void MinimumCoinCount_RejectsInvalidInputs()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            DynamicProgrammingAlgorithms.MinimumCoinCount([1], -1));
        Assert.Throws<ArgumentException>(() =>
            DynamicProgrammingAlgorithms.MinimumCoinCount([0, 2], 5));
    }
}
