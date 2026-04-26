/*
Program 157: Remove Duplicates Array
Level: Level 04 - Data Structures & Algorithms
Folder: Level04_DataStructures_Algorithms
File Name: Program157_RemoveDuplicatesArray.cs

Description: Removes duplicate values from an integer array.

Sample Input:
6
3
5
3
7
5
9

Example Output:
Unique Values: 3 5 7 9

Explanation: A HashSet tracks which values have already been printed.
*/
using System;
using System.Collections.Generic;

class Program157_RemoveDuplicatesArray
{
    static void Main()
    {
        Console.Write("Enter array size: ");
        int size = int.Parse(Console.ReadLine() ?? "0");
        HashSet<int> seen = new HashSet<int>();
        List<int> unique = new List<int>();

        for (int i = 0; i < size; i++)
        {
            int number = int.Parse(Console.ReadLine() ?? "0");
            if (seen.Add(number))
                unique.Add(number);
        }

        Console.Write("Unique Values: ");
        foreach (int number in unique)
            Console.Write($"{number} ");
        Console.WriteLine();
    }
}

