/*
Program 195: Sliding Window Max Sum
Level: Level 04 - Data Structures & Algorithms
Folder: Level04_DataStructures_Algorithms
File Name: Program195_SlidingWindowMaxSum.cs

Description: Finds the maximum sum of any contiguous subarray of size k.

Sample Input:
6
2
1
5
1
3
2
3

Example Output:
Maximum Window Sum = 9

Explanation: The sliding window updates the sum by adding the next value and removing the oldest value.
*/
using System;

class Program195_SlidingWindowMaxSum
{
    static void Main()
    {
        Console.Write("Enter array size: ");
        int size = int.Parse(Console.ReadLine() ?? "0");
        int[] numbers = new int[size];
        for (int i = 0; i < size; i++)
            numbers[i] = int.Parse(Console.ReadLine() ?? "0");

        Console.Write("Enter window size: ");
        int k = int.Parse(Console.ReadLine() ?? "1");
        int windowSum = 0;
        for (int i = 0; i < k; i++)
            windowSum += numbers[i];

        int maxSum = windowSum;
        for (int i = k; i < size; i++)
        {
            windowSum += numbers[i] - numbers[i - k];
            maxSum = Math.Max(maxSum, windowSum);
        }

        Console.WriteLine($"Maximum Window Sum = {maxSum}");
    }
}

