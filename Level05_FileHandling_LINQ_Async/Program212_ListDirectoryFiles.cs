/*
Program 212: List Directory Files
Level: Level 05 - File Handling, LINQ & Async
Folder: Level05_FileHandling_LINQ_Async
File Name: Program212_ListDirectoryFiles.cs

Description: Lists all text files in a directory.

Sample Input:
No input

Example Output:
Files:
a.txt
b.txt

Explanation: Directory.GetFiles returns file paths that match the requested search pattern.
*/
using System;
using System.IO;

class Program212_ListDirectoryFiles
{
    static void Main()
    {
        Directory.CreateDirectory("FileListDemo");
        File.WriteAllText(Path.Combine("FileListDemo", "a.txt"), "A");
        File.WriteAllText(Path.Combine("FileListDemo", "b.txt"), "B");

        Console.WriteLine("Files:");
        foreach (string file in Directory.GetFiles("FileListDemo", "*.txt"))
            Console.WriteLine(Path.GetFileName(file));
    }
}

