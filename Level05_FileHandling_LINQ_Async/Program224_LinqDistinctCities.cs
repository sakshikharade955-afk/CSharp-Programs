/*
Program 224: LINQ Distinct Cities
Level: Level 05 - File Handling, LINQ & Async
Folder: Level05_FileHandling_LINQ_Async
File Name: Program224_LinqDistinctCities.cs

Description: Displays distinct city names from a list.

Sample Input:
No input

Example Output:
Cities: Pune Mumbai Delhi

Explanation: Distinct removes duplicate values from a sequence.
*/
using System;
using System.Linq;

class Program224_LinqDistinctCities
{
    static void Main()
    {
        string[] cities = { "Pune", "Mumbai", "Pune", "Delhi", "Mumbai" };
        var distinctCities = cities.Distinct();

        Console.Write("Cities: ");
        foreach (string city in distinctCities)
            Console.Write($"{city} ");
        Console.WriteLine();
    }
}

