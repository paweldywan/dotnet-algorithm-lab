using AlgorithmicProblems.Stacks;

namespace AlgorithmicProblems.Tests;

public class StackAlgorithmsTests
{
    [Theory]
    [InlineData("()", true)]
    [InlineData("([]{})", true)]
    [InlineData("([)]", false)]
    [InlineData("(((", false)]
    [InlineData("", true)]
    [InlineData("(a)", false)]
    public void HasValidBrackets_ValidatesNestingAndInputCharacters(string value, bool expected)
    {
        Assert.Equal(expected, StackAlgorithms.HasValidBrackets(value));
    }
}
