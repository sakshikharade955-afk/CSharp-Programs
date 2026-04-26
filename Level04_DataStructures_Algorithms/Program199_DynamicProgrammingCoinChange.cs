/*
Program 199: Dynamic Programming Coin Change
Level: Level 04 - Data Structures & Algorithms
Folder: Level04_DataStructures_Algorithms
File Name: Program199_DynamicProgrammingCoinChange.cs

Description: Finds the minimum number of coins needed to make an amount.

Sample Input:
11

Example Output:
Minimum Coins = 3

Explanation: The DP table stores the best answer for every amount from 0 to the target.
*/
using System;

class Program199_DynamicProgrammingCoinChange
{
    static void Main()
    {
        int[] coins = { 1, 2, 5 };
        Console.Write("Enter amount: ");
        int amount = int.Parse(Console.ReadLine() ?? "0");
        int[] dp = new int[amount + 1];

        for (int i = 1; i <= amount; i++)
            dp[i] = amount + 1;

        for (int value = 1; value <= amount; value++)
            foreach (int coin in coins)
                if (coin <= value)
                    dp[value] = Math.Min(dp[value], dp[value - coin] + 1);

        Console.WriteLine(dp[amount] > amount ? "Amount cannot be formed." : $"Minimum Coins = {dp[amount]}");
    }
}

