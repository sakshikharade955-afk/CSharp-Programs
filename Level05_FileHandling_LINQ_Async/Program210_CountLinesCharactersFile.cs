/*
Program 210: Count Lines Characters File
Level: Level 05 - File Handling, LINQ & Async
Folder: Level05_FileHandling_LINQ_Async
File Name: Program210_CountLinesCharactersFile.cs

Description: Counts lines and characters in a text file.

Sample Input:
No input

Example Output:
Lines = 3
Characters = 16

Explanation: ReadAllLines counts lines while ReadAllText exposes the complete character count.
*/
using System;
using System.IO;

class Program210_CountLinesCharactersFile
{
    static void Main()
    {
        File.WriteAllLines("stats.txt", new[] { "One", "Two", "Three" });
        string[] lines = File.ReadAllLines("stats.txt");
        string text = File.ReadAllText("stats.txt");
        Console.WriteLine($"Lines = {lines.Length}");
        Console.WriteLine($"Characters = {text.Length}");
    }
}

