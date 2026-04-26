/*
Program 231: LINQ From File Numbers
Level: Level 05 - File Handling, LINQ & Async
Folder: Level05_FileHandling_LINQ_Async
File Name: Program231_LinqFromFileNumbers.cs

Description: Reads numbers from a file and filters values greater than 50.

Sample Input:
No input

Example Output:
Large Numbers: 60 75 90

Explanation: File lines are parsed into integers and filtered using LINQ.
*/
using System;
using System.IO;
using System.Linq;

class Program231_LinqFromFileNumbers
{
    static void Main()
    {
        File.WriteAllLines("numbers.txt", new[] { "10", "60", "35", "75", "90" });
        var largeNumbers = File.ReadLines("numbers.txt")
            .Select(int.Parse)
            .Where(number => number > 50);

        Console.Write("Large Numbers: ");
        foreach (int number in largeNumbers)
            Console.Write($"{number} ");
        Console.WriteLine();
    }
}

