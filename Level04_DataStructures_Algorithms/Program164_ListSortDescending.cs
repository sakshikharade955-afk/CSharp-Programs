/*
Program 164: List Sort Descending
Level: Level 04 - Data Structures & Algorithms
Folder: Level04_DataStructures_Algorithms
File Name: Program164_ListSortDescending.cs

Description: Sorts a list of integers in descending order.

Sample Input:
No input

Example Output:
Sorted Descending: 9 7 5 2 1

Explanation: List.Sort orders values ascending, and Reverse flips the order.
*/
using System;
using System.Collections.Generic;

class Program164_ListSortDescending
{
    static void Main()
    {
        List<int> numbers = new List<int> { 5, 1, 9, 2, 7 };
        numbers.Sort();
        numbers.Reverse();

        Console.Write("Sorted Descending: ");
        foreach (int number in numbers)
            Console.Write($"{number} ");
        Console.WriteLine();
    }
}

