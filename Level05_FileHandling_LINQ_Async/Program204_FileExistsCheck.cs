/*
Program 204: File Exists Check
Level: Level 05 - File Handling, LINQ & Async
Folder: Level05_FileHandling_LINQ_Async
File Name: Program204_FileExistsCheck.cs

Description: Checks whether a file exists before reading it.

Sample Input:
No input

Example Output:
notes.txt exists.

Explanation: File.Exists prevents read attempts against missing files.
*/
using System;
using System.IO;

class Program204_FileExistsCheck
{
    static void Main()
    {
        File.WriteAllText("notes.txt", "Important notes");
        Console.WriteLine(File.Exists("notes.txt") ? "notes.txt exists." : "notes.txt does not exist.");
    }
}

