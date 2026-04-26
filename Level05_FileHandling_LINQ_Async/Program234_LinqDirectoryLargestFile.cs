/*
Program 234: LINQ Directory Largest File
Level: Level 05 - File Handling, LINQ & Async
Folder: Level05_FileHandling_LINQ_Async
File Name: Program234_LinqDirectoryLargestFile.cs

Description: Finds the largest file in a directory using LINQ.

Sample Input:
No input

Example Output:
Largest File = large.txt

Explanation: FileInfo objects are ordered by Length to locate the largest file.
*/
using System;
using System.IO;
using System.Linq;

class Program234_LinqDirectoryLargestFile
{
    static void Main()
    {
        Directory.CreateDirectory("SizeDemo");
        File.WriteAllText(Path.Combine("SizeDemo", "small.txt"), "abc");
        File.WriteAllText(Path.Combine("SizeDemo", "large.txt"), "abcdefghijklmnopqrstuvwxyz");

        FileInfo largest = Directory.GetFiles("SizeDemo")
            .Select(path => new FileInfo(path))
            .OrderByDescending(info => info.Length)
            .First();

        Console.WriteLine($"Largest File = {largest.Name}");
    }
}

