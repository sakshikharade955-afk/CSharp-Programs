/*
Program 179: Counting Sort Non Negative
Level: Level 04 - Data Structures & Algorithms
Folder: Level04_DataStructures_Algorithms
File Name: Program179_CountingSortNonNegative.cs

Description: Sorts non-negative integers using counting sort.

Sample Input:
6
4
2
2
8
3
3

Example Output:
Sorted: 2 2 3 3 4 8

Explanation: Counting sort counts occurrences and rebuilds the array in sorted order.
*/
using System;

class Program179_CountingSortNonNegative
{
    static void Main()
    {
        Console.Write("Enter array size: ");
        int size = int.Parse(Console.ReadLine() ?? "0");
        int[] numbers = new int[size];
        int maximum = 0;

        for (int i = 0; i < size; i++)
        {
            numbers[i] = int.Parse(Console.ReadLine() ?? "0");
            if (numbers[i] > maximum)
                maximum = numbers[i];
        }

        int[] counts = new int[maximum + 1];
        foreach (int number in numbers)
            counts[number]++;

        Console.Write("Sorted: ");
        for (int value = 0; value < counts.Length; value++)
            for (int count = 0; count < counts[value]; count++)
                Console.Write($"{value} ");
        Console.WriteLine();
    }
}

