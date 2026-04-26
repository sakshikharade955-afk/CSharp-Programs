/*
Program 170: HashSet Intersection
Level: Level 04 - Data Structures & Algorithms
Folder: Level04_DataStructures_Algorithms
File Name: Program170_HashSetIntersection.cs

Description: Finds common values between two sets.

Sample Input:
No input

Example Output:
Common Values: 3 4

Explanation: HashSet.IntersectWith keeps only values that exist in both sets.
*/
using System;
using System.Collections.Generic;

class Program170_HashSetIntersection
{
    static void Main()
    {
        HashSet<int> first = new HashSet<int> { 1, 2, 3, 4 };
        HashSet<int> second = new HashSet<int> { 3, 4, 5, 6 };
        first.IntersectWith(second);

        Console.Write("Common Values: ");
        foreach (int number in first)
            Console.Write($"{number} ");
        Console.WriteLine();
    }
}

