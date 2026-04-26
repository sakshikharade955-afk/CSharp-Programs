/*
Program 221: LINQ Filter Even Numbers
Level: Level 05 - File Handling, LINQ & Async
Folder: Level05_FileHandling_LINQ_Async
File Name: Program221_LinqFilterEvenNumbers.cs

Description: Filters even numbers from an integer array using LINQ.

Sample Input:
No input

Example Output:
Even Numbers: 2 4 6 8

Explanation: Where applies a predicate to select matching values.
*/
using System;
using System.Linq;

class Program221_LinqFilterEvenNumbers
{
    static void Main()
    {
        int[] numbers = { 1, 2, 3, 4, 5, 6, 7, 8 };
        var evens = numbers.Where(number => number % 2 == 0);

        Console.Write("Even Numbers: ");
        foreach (int number in evens)
            Console.Write($"{number} ");
        Console.WriteLine();
    }
}

