/*
Program 207: Delete File Example
Level: Level 05 - File Handling, LINQ & Async
Folder: Level05_FileHandling_LINQ_Async
File Name: Program207_DeleteFileExample.cs

Description: Deletes a temporary file if it exists.

Sample Input:
No input

Example Output:
temporary.txt deleted.

Explanation: File.Delete removes a file from disk after an existence check.
*/
using System;
using System.IO;

class Program207_DeleteFileExample
{
    static void Main()
    {
        File.WriteAllText("temporary.txt", "Delete me");
        if (File.Exists("temporary.txt"))
        {
            File.Delete("temporary.txt");
            Console.WriteLine("temporary.txt deleted.");
        }
        else
        {
            Console.WriteLine("temporary.txt not found.");
        }
    }
}

