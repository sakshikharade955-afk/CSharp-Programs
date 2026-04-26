/*
Program 198: Dynamic Programming Fibonacci
Level: Level 04 - Data Structures & Algorithms
Folder: Level04_DataStructures_Algorithms
File Name: Program198_DynamicProgrammingFibonacci.cs

Description: Calculates a Fibonacci number using bottom-up dynamic programming.

Sample Input:
10

Example Output:
Fibonacci = 55

Explanation: Dynamic programming stores earlier Fibonacci values and reuses them.
*/
using System;

class Program198_DynamicProgrammingFibonacci
{
    static void Main()
    {
        Console.Write("Enter n: ");
        int n = int.Parse(Console.ReadLine() ?? "0");
        if (n <= 1)
        {
            Console.WriteLine($"Fibonacci = {n}");
            return;
        }

        long[] dp = new long[n + 1];
        dp[0] = 0;
        dp[1] = 1;
        for (int i = 2; i <= n; i++)
            dp[i] = dp[i - 1] + dp[i - 2];

        Console.WriteLine($"Fibonacci = {dp[n]}");
    }
}

