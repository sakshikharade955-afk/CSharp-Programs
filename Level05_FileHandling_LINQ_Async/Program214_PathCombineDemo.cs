/*
Program 214: Path Combine Demo
Level: Level 05 - File Handling, LINQ & Async
Folder: Level05_FileHandling_LINQ_Async
File Name: Program214_PathCombineDemo.cs

Description: Builds a safe file path using Path.Combine.

Sample Input:
No input

Example Output:
Created: Output/result.txt

Explanation: Path.Combine handles directory separators correctly across operating systems.
*/
using System;
using System.IO;

class Program214_PathCombineDemo
{
    static void Main()
    {
        string folder = "Output";
        string path = Path.Combine(folder, "result.txt");
        Directory.CreateDirectory(folder);
        File.WriteAllText(path, "Combined path example");
        Console.WriteLine($"Created: {path}");
    }
}

