/*
Program 173: Binary Search Recursive
Level: Level 04 - Data Structures & Algorithms
Folder: Level04_DataStructures_Algorithms
File Name: Program173_BinarySearchRecursive.cs

Description: Searches a sorted array using recursive binary search.

Sample Input:
5
2
4
6
8
10
8

Example Output:
Found at index 3

Explanation: The recursive method calls itself on the half where the target may exist.
*/
using System;

class Program173_BinarySearchRecursive
{
    static int BinarySearch(int[] numbers, int target, int left, int right)
    {
        if (left > right)
            return -1;

        int middle = left + (right - left) / 2;
        if (numbers[middle] == target)
            return middle;

        return numbers[middle] < target
            ? BinarySearch(numbers, target, middle + 1, right)
            : BinarySearch(numbers, target, left, middle - 1);
    }

    static void Main()
    {
        Console.Write("Enter sorted array size: ");
        int size = int.Parse(Console.ReadLine() ?? "0");
        int[] numbers = new int[size];
        for (int i = 0; i < size; i++)
            numbers[i] = int.Parse(Console.ReadLine() ?? "0");

        Console.Write("Enter target: ");
        int target = int.Parse(Console.ReadLine() ?? "0");
        int index = BinarySearch(numbers, target, 0, size - 1);
        Console.WriteLine(index >= 0 ? $"Found at index {index}" : "Target not found.");
    }
}

