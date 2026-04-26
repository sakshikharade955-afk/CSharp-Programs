/*
Program 153: Array Maximum Minimum
Level: Level 04 - Data Structures & Algorithms
Folder: Level04_DataStructures_Algorithms
File Name: Program153_ArrayMaximumMinimum.cs

Description: Finds the largest and smallest values in an array.

Sample Input:
5
9
2
17
4
11

Example Output:
Maximum = 17
Minimum = 2

Explanation: The algorithm scans each element and updates maximum and minimum trackers.
*/
using System;

class Program153_ArrayMaximumMinimum
{
    static void Main()
    {
        Console.Write("Enter array size: ");
        int size = int.Parse(Console.ReadLine() ?? "0");
        int[] numbers = new int[size];

        for (int i = 0; i < size; i++)
        {
            Console.Write($"Element {i + 1}: ");
            numbers[i] = int.Parse(Console.ReadLine() ?? "0");
        }

        int maximum = numbers[0];
        int minimum = numbers[0];

        foreach (int number in numbers)
        {
            if (number > maximum) maximum = number;
            if (number < minimum) minimum = number;
        }

        Console.WriteLine($"Maximum = {maximum}");
        Console.WriteLine($"Minimum = {minimum}");
    }
}

