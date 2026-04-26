/*
Program 247: Async LINQ Processing
Level: Level 05 - File Handling, LINQ & Async
Folder: Level05_FileHandling_LINQ_Async
File Name: Program247_AsyncLinqProcessing.cs

Description: Gets data asynchronously and processes it with LINQ.

Sample Input:
No input

Example Output:
Processed Values: 4 16 36

Explanation: Async methods can return collections that are then queried with LINQ.
*/
using System;
using System.Linq;
using System.Threading.Tasks;

class Program247_AsyncLinqProcessing
{
    static async Task<int[]> GetNumbersAsync()
    {
        await Task.Delay(100);
        return new[] { 1, 2, 3, 4, 5, 6 };
    }

    static async Task Main()
    {
        int[] numbers = await GetNumbersAsync();
        var processed = numbers.Where(number => number % 2 == 0).Select(number => number * number);

        Console.Write("Processed Values: ");
        foreach (int value in processed)
            Console.Write($"{value} ");
        Console.WriteLine();
    }
}

