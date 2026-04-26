/*
Program 211: Create Directory Example
Level: Level 05 - File Handling, LINQ & Async
Folder: Level05_FileHandling_LINQ_Async
File Name: Program211_CreateDirectoryExample.cs

Description: Creates a directory if it does not already exist.

Sample Input:
No input

Example Output:
Directory ready: Reports

Explanation: Directory.CreateDirectory is safe to call even when the directory already exists.
*/
using System;
using System.IO;

class Program211_CreateDirectoryExample
{
    static void Main()
    {
        Directory.CreateDirectory("Reports");
        Console.WriteLine("Directory ready: Reports");
    }
}

