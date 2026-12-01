namespace AlgorithmicProblems.Arrays;

public static class ArrayAlgorithms
{
    public static (int FirstIndex, int SecondIndex)? TwoSum(IReadOnlyList<int> numbers, int target)
    {
        ArgumentNullException.ThrowIfNull(numbers);

        var firstIndexByValue = new Dictionary<int, int>();
        for (var index = 0; index < numbers.Count; index++)
        {
            var complement = (long)target - numbers[index];
            if (complement is >= int.MinValue and <= int.MaxValue
                && firstIndexByValue.TryGetValue((int)complement, out var firstIndex))
            {
                return (firstIndex, index);
            }

            firstIndexByValue.TryAdd(numbers[index], index);
        }

        return null;
    }

    public static int LongestSubstringWithoutRepeatingCharacters(string value)
    {
        ArgumentNullException.ThrowIfNull(value);

        var lastIndexByCharacter = new Dictionary<char, int>();
        var windowStart = 0;
        var longestLength = 0;

        for (var index = 0; index < value.Length; index++)
        {
            var character = value[index];
            if (lastIndexByCharacter.TryGetValue(character, out var previousIndex))
            {
                windowStart = Math.Max(windowStart, previousIndex + 1);
            }

            lastIndexByCharacter[character] = index;
            longestLength = Math.Max(longestLength, index - windowStart + 1);
        }

        return longestLength;
    }

    public static bool AreAnagrams(string first, string second)
    {
        ArgumentNullException.ThrowIfNull(first);
        ArgumentNullException.ThrowIfNull(second);

        if (first.Length != second.Length)
        {
            return false;
        }

        var characterCounts = new Dictionary<char, int>();
        foreach (var character in first)
        {
            characterCounts.TryGetValue(character, out var count);
            characterCounts[character] = count + 1;
        }

        foreach (var character in second)
        {
            if (!characterCounts.TryGetValue(character, out var count))
            {
                return false;
            }

            if (count == 1)
            {
                characterCounts.Remove(character);
            }
            else
            {
                characterCounts[character] = count - 1;
            }
        }

        return characterCounts.Count == 0;
    }

    public static int BinarySearch(ReadOnlySpan<int> sortedNumbers, int target)
    {
        var low = 0;
        var high = sortedNumbers.Length - 1;

        while (low <= high)
        {
            var middle = low + ((high - low) / 2);
            var candidate = sortedNumbers[middle];

            if (candidate == target)
            {
                return middle;
            }

            if (candidate < target)
            {
                low = middle + 1;
            }
            else
            {
                high = middle - 1;
            }
        }

        return -1;
    }
}
