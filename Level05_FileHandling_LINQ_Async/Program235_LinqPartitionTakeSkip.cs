/*
Program 235: LINQ Partition Take Skip
Level: Level 05 - File Handling, LINQ & Async
Folder: Level05_FileHandling_LINQ_Async
File Name: Program235_LinqPartitionTakeSkip.cs

Description: Demonstrates paging with Skip and Take.

Sample Input:
No input

Example Output:
Page 2: 4 5 6

Explanation: Skip bypasses earlier records and Take limits how many records are returned.
*/
using System;
using System.Linq;

class Program235_LinqPartitionTakeSkip
{
    static void Main()
    {
        int[] values = Enumerable.Range(1, 10).ToArray();
        var pageTwo = values.Skip(3).Take(3);

        Console.Write("Page 2: ");
        foreach (int value in pageTwo)
            Console.Write($"{value} ");
        Console.WriteLine();
    }
}

