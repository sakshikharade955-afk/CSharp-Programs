/*
Program 194: Max Subarray Kadane
Level: Level 04 - Data Structures & Algorithms
Folder: Level04_DataStructures_Algorithms
File Name: Program194_MaxSubarrayKadane.cs

Description: Finds the maximum subarray sum using Kadane's algorithm.

Sample Input:
5
-2
1
-3
4
5

Example Output:
Maximum Subarray Sum = 9

Explanation: Kadane's algorithm keeps the best sum ending at the current position and the best overall sum.
*/
using System;

class Program194_MaxSubarrayKadane
{
    static void Main()
    {
        Console.Write("Enter array size: ");
        int size = int.Parse(Console.ReadLine() ?? "0");
        int currentBest = 0;
        int overallBest = int.MinValue;

        for (int i = 0; i < size; i++)
        {
            int number = int.Parse(Console.ReadLine() ?? "0");
            currentBest = i == 0 ? number : Math.Max(number, currentBest + number);
            overallBest = Math.Max(overallBest, currentBest);
        }

        Console.WriteLine($"Maximum Subarray Sum = {overallBest}");
    }
}

