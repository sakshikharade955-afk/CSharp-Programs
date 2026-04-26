/*
Program 208: Read File Line By Line
Level: Level 05 - File Handling, LINQ & Async
Folder: Level05_FileHandling_LINQ_Async
File Name: Program208_ReadFileLineByLine.cs

Description: Reads and prints each line from a text file.

Sample Input:
No input

Example Output:
Line 1: Alpha
Line 2: Beta
Line 3: Gamma

Explanation: File.ReadLines streams file lines and works well for line-based processing.
*/
using System;
using System.IO;

class Program208_ReadFileLineByLine
{
    static void Main()
    {
        File.WriteAllLines("lines.txt", new[] { "Alpha", "Beta", "Gamma" });
        int lineNumber = 1;
        foreach (string line in File.ReadLines("lines.txt"))
        {
            Console.WriteLine($"Line {lineNumber}: {line}");
            lineNumber++;
        }
    }
}

