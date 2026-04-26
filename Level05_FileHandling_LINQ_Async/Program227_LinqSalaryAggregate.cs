/*
Program 227: LINQ Salary Aggregate
Level: Level 05 - File Handling, LINQ & Async
Folder: Level05_FileHandling_LINQ_Async
File Name: Program227_LinqSalaryAggregate.cs

Description: Calculates salary totals, averages, and maximums with LINQ.

Sample Input:
No input

Example Output:
Total = 180000
Average = 60000.00
Highest = 75000

Explanation: LINQ aggregate methods summarize numeric sequences.
*/
using System;
using System.Linq;

class Program227_LinqSalaryAggregate
{
    static void Main()
    {
        int[] salaries = { 45000, 60000, 75000 };
        Console.WriteLine($"Total = {salaries.Sum()}");
        Console.WriteLine($"Average = {salaries.Average():F2}");
        Console.WriteLine($"Highest = {salaries.Max()}");
    }
}

