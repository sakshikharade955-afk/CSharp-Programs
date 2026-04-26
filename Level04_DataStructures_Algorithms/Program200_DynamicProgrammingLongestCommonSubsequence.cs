/*
Program 200: Dynamic Programming Longest Common Subsequence
Level: Level 04 - Data Structures & Algorithms
Folder: Level04_DataStructures_Algorithms
File Name: Program200_DynamicProgrammingLongestCommonSubsequence.cs

Description: Finds the length of the longest common subsequence between two strings.

Sample Input:
abcde
ace

Example Output:
LCS Length = 3

Explanation: A two-dimensional DP table stores best subsequence lengths for prefixes of both strings.
*/
using System;

class Program200_DynamicProgrammingLongestCommonSubsequence
{
    static void Main()
    {
        Console.Write("Enter first string: ");
        string first = Console.ReadLine() ?? string.Empty;
        Console.Write("Enter second string: ");
        string second = Console.ReadLine() ?? string.Empty;
        int[,] dp = new int[first.Length + 1, second.Length + 1];

        for (int i = 1; i <= first.Length; i++)
        {
            for (int j = 1; j <= second.Length; j++)
            {
                if (first[i - 1] == second[j - 1])
                    dp[i, j] = dp[i - 1, j - 1] + 1;
                else
                    dp[i, j] = Math.Max(dp[i - 1, j], dp[i, j - 1]);
            }
        }

        Console.WriteLine($"LCS Length = {dp[first.Length, second.Length]}");
    }
}

