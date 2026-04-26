/*
Program 172: Binary Search Iterative
Level: Level 04 - Data Structures & Algorithms
Folder: Level04_DataStructures_Algorithms
File Name: Program172_BinarySearchIterative.cs

Description: Searches a sorted array using iterative binary search.

Sample Input:
5
3
6
9
12
15
12

Example Output:
Found at index 3

Explanation: Binary search repeatedly halves the search range.
*/
using System;

class Program172_BinarySearchIterative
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
        int index = -1;

        while (left <= right)
        {
            int middle = left + (right - left) / 2;
            if (numbers[middle] == target)
            {
                index = middle;
                break;
            }
            if (numbers[middle] < target)
                left = middle + 1;
            else
                right = middle - 1;
        }

        Console.WriteLine(index >= 0 ? $"Found at index {index}" : "Target not found.");
    }
}

