namespace AlgorithmicProblems.DynamicProgramming;

public static class DynamicProgrammingAlgorithms
{
    public static int MinimumCoinCount(IEnumerable<int> coinDenominations, int amount)
    {
        ArgumentNullException.ThrowIfNull(coinDenominations);
        ArgumentOutOfRangeException.ThrowIfNegative(amount);

        var coins = coinDenominations.ToArray();
        if (coins.Any(coin => coin <= 0))
        {
            throw new ArgumentException("Coin denominations must be positive.", nameof(coinDenominations));
        }

        var minimumCoins = new int[amount + 1];
        Array.Fill(minimumCoins, amount + 1);
        minimumCoins[0] = 0;

        for (var currentAmount = 1; currentAmount <= amount; currentAmount++)
        {
            foreach (var coin in coins)
            {
                if (coin <= currentAmount)
                {
                    minimumCoins[currentAmount] = Math.Min(
                        minimumCoins[currentAmount],
                        minimumCoins[currentAmount - coin] + 1);
                }
            }
        }

        return minimumCoins[amount] == amount + 1 ? -1 : minimumCoins[amount];
    }
}
