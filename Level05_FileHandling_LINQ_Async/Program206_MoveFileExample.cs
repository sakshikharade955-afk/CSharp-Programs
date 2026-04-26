/*
Program 206: Move File Example
Level: Level 05 - File Handling, LINQ & Async
Folder: Level05_FileHandling_LINQ_Async
File Name: Program206_MoveFileExample.cs

Description: Moves a file from one name to another.

Sample Input:
No input

Example Output:
File moved to archive.txt

Explanation: File.Move relocates or renames a file. Existing destination is removed first for a repeatable example.
*/
using System;
using System.IO;

class Program206_MoveFileExample
{
    static void Main()
    {
        File.WriteAllText("draft.txt", "Archived content");
        if (File.Exists("archive.txt"))
            File.Delete("archive.txt");
        File.Move("draft.txt", "archive.txt");
        Console.WriteLine("File moved to archive.txt");
    }
}

