using AlgorithmicProblems.Arrays;

namespace AlgorithmicProblems.Tests;

public class ArrayAlgorithmsTests
{
    [Fact]
    public void TwoSum_ReturnsDistinctIndicesForFirstMatchingPair()
    {
        var result = ArrayAlgorithms.TwoSum([2, 7, 11, 15, 7], 9);

        Assert.Equal((0, 1), result);
    }

    [Fact]
    public void TwoSum_HandlesDuplicateValuesAndNoSolution()
    {
        Assert.Equal((0, 1), ArrayAlgorithms.TwoSum([4, 4], 8));
        Assert.Null(ArrayAlgorithms.TwoSum([1, 2, 3], 10));
    }

    [Fact]
    public void TwoSum_DoesNotMatchUsingOverflowedComplement()
    {
        Assert.Null(ArrayAlgorithms.TwoSum([int.MinValue, 0], int.MaxValue));
    }

    [Fact]
    public void LongestSubstringWithoutRepeatingCharacters_UsesSlidingWindow()
    {
        Assert.Equal(3, ArrayAlgorithms.LongestSubstringWithoutRepeatingCharacters("abcabcbb"));
        Assert.Equal(1, ArrayAlgorithms.LongestSubstringWithoutRepeatingCharacters("bbbbb"));
        Assert.Equal(0, ArrayAlgorithms.LongestSubstringWithoutRepeatingCharacters(""));
        Assert.Equal(3, ArrayAlgorithms.LongestSubstringWithoutRepeatingCharacters("abba!"));
    }

    [Theory]
    [InlineData("listen", "silent", true)]
    [InlineData("aab", "abb", false)]
    [InlineData("Tea", "eat", false)]
    [InlineData("", "", true)]
    public void AreAnagrams_IsCaseSensitiveAndComparesCharacterCounts(
        string first,
        string second,
        bool expected)
    {
        Assert.Equal(expected, ArrayAlgorithms.AreAnagrams(first, second));
    }

    [Fact]
    public void BinarySearch_FindsValuesAndReportsMissingValues()
    {
        int[] values = [-4, 0, 3, 9, 12];

        Assert.Equal(3, ArrayAlgorithms.BinarySearch(values, 9));
        Assert.Equal(-1, ArrayAlgorithms.BinarySearch(values, 7));
        Assert.Equal(-1, ArrayAlgorithms.BinarySearch([], 7));
    }

    [Fact]
    public void Methods_RejectNullStringOrCollectionInputs()
    {
        Assert.Throws<ArgumentNullException>(() => ArrayAlgorithms.TwoSum(null!, 0));
        Assert.Throws<ArgumentNullException>(() => ArrayAlgorithms.LongestSubstringWithoutRepeatingCharacters(null!));
        Assert.Throws<ArgumentNullException>(() => ArrayAlgorithms.AreAnagrams(null!, ""));
    }
}
