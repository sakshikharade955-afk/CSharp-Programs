/*
Program 163: List Add Remove Search
Level: Level 04 - Data Structures & Algorithms
Folder: Level04_DataStructures_Algorithms
File Name: Program163_ListAddRemoveSearch.cs

Description: Demonstrates adding, removing, and searching values in a List.

Sample Input:
No input

Example Output:
Contains 30: True
List: 10 30 40

Explanation: List<T> is a dynamic array that can grow and shrink.
*/
using System;
using System.Collections.Generic;

class Program163_ListAddRemoveSearch
{
    static void Main()
    {
        List<int> numbers = new List<int> { 10, 20, 30 };
        numbers.Add(40);
        numbers.Remove(20);

        Console.WriteLine($"Contains 30: {numbers.Contains(30)}");
        Console.Write("List: ");
        foreach (int number in numbers)
            Console.Write($"{number} ");
        Console.WriteLine();
    }
}

