/*
Program 232: LINQ Word Frequency File
Level: Level 05 - File Handling, LINQ & Async
Folder: Level05_FileHandling_LINQ_Async
File Name: Program232_LinqWordFrequencyFile.cs

Description: Counts word frequency in a file using LINQ.

Sample Input:
No input

Example Output:
csharp = 2
linq = 1
files = 1

Explanation: Words are normalized, grouped, and counted.
*/
using System;
using System.IO;
using System.Linq;

class Program232_LinqWordFrequencyFile
{
    static void Main()
    {
        File.WriteAllText("wordfreq.txt", "csharp linq files csharp");
        var groups = File.ReadAllText("wordfreq.txt")
            .Split(' ', StringSplitOptions.RemoveEmptyEntries)
            .GroupBy(word => word.ToLower())
            .Select(group => new { Word = group.Key, Count = group.Count() });

        foreach (var group in groups)
            Console.WriteLine($"{group.Word} = {group.Count}");
    }
}

