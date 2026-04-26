/*
Program 191: Two Sum Hash Map
Level: Level 04 - Data Structures & Algorithms
Folder: Level04_DataStructures_Algorithms
File Name: Program191_TwoSumHashMap.cs

Description: Finds two numbers in an array that add up to a target.

Sample Input:
4
2
7
11
15
9

Example Output:
Pair found: 2 + 7 = 9

Explanation: A dictionary stores previously seen values so complements can be found quickly.
*/
using System;
using System.Collections.Generic;

class Program191_TwoSumHashMap
{
    static void Main()
    {
        Console.Write("Enter array size: ");
        int size = int.Parse(Console.ReadLine() ?? "0");
        int[] numbers = new int[size];
        for (int i = 0; i < size; i++)
            numbers[i] = int.Parse(Console.ReadLine() ?? "0");

        Console.Write("Enter target: ");
        int target = int.Parse(Console.ReadLine() ?? "0");
        Dictionary<int, int> seen = new Dictionary<int, int>();

        for (int i = 0; i < size; i++)
        {
            int complement = target - numbers[i];
            if (seen.ContainsKey(complement))
            {
                Console.WriteLine($"Pair found: {complement} + {numbers[i]} = {target}");
                return;
            }

            seen[numbers[i]] = i;
        }

        Console.WriteLine("No pair found.");
    }
}

