/*
Program 205: Copy File Example
Level: Level 05 - File Handling, LINQ & Async
Folder: Level05_FileHandling_LINQ_Async
File Name: Program205_CopyFileExample.cs

Description: Copies one text file to another file.

Sample Input:
No input

Example Output:
File copied to backup.txt

Explanation: File.Copy duplicates file content, and the overwrite flag allows replacing an existing destination.
*/
using System;
using System.IO;

class Program205_CopyFileExample
{
    static void Main()
    {
        File.WriteAllText("original.txt", "Backup this content.");
        File.Copy("original.txt", "backup.txt", true);
        Console.WriteLine("File copied to backup.txt");
    }
}

