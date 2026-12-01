namespace AlgorithmicProblems.Stacks;

public static class StackAlgorithms
{
    public static bool HasValidBrackets(string value)
    {
        ArgumentNullException.ThrowIfNull(value);

        var openingBrackets = new Stack<char>();
        foreach (var character in value)
        {
            switch (character)
            {
                case '(':
                case '[':
                case '{':
                    openingBrackets.Push(character);
                    break;
                case ')':
                case ']':
                case '}':
                    if (openingBrackets.Count == 0 || !Matches(openingBrackets.Pop(), character))
                    {
                        return false;
                    }

                    break;
                default:
                    return false;
            }
        }

        return openingBrackets.Count == 0;
    }

    private static bool Matches(char opening, char closing) =>
        (opening, closing) is ('(', ')') or ('[', ']') or ('{', '}');
}
