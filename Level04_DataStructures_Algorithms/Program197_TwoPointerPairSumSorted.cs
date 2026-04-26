/*
Program 197: Two Pointer Pair Sum Sorted
Level: Level 04 - Data Structures & Algorithms
Folder: Level04_DataStructures_Algorithms
File Name: Program197_TwoPointerPairSumSorted.cs

Description: Finds a target pair in a sorted array using two pointers.

Sample Input:
5
1
2
4
7
11
9

Example Output:
Pair found: 2 + 7 = 9

Explanation: The left and right pointers move inward based on the current sum.
*/
using System;

class Program197_TwoPointerPairSumSorted
{
    static void Main()
    {
        Console.Write("Enter sorted array size: ");
        int size = int.Parse(Console.ReadLine() ?? "0");
        int[] numbers = new int[size];
        for (int i = 0; i < size; i++)
            numbers[i] = int.Parse(Console.ReadLine() ?? "0");

        Console.Write("Enter target: ");
        int target = int.Parse(Console.ReadLine() ?? "0");
        int left = 0;
        int right = size - 1;

        while (left < right)
        {
            int sum = numbers[left] + numbers[right];
            if (sum == target)
            {
                Console.WriteLine($"Pair found: {numbers[left]} + {numbers[right]} = {target}");
                return;
            }

            if (sum < target)
                left++;
            else
                right--;
        }

        Console.WriteLine("No pair found.");
    }
}

