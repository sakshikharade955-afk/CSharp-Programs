/*
Program 171: Linear Search
Level: Level 04 - Data Structures & Algorithms
Folder: Level04_DataStructures_Algorithms
File Name: Program171_LinearSearch.cs

Description: Searches an array sequentially for a target value.

Sample Input:
5
4
8
15
16
23
15

Example Output:
Found at index 2

Explanation: Linear search checks each element one by one until the target is found.
*/
using System;

class Program171_LinearSearch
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
        int index = -1;

        for (int i = 0; i < size; i++)
        {
            if (numbers[i] == target)
            {
                index = i;
                break;
            }
        }

        Console.WriteLine(index >= 0 ? $"Found at index {index}" : "Target not found.");
    }
}

