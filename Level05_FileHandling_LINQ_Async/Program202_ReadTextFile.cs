/*
Program 202: Read Text File
Level: Level 05 - File Handling, LINQ & Async
Folder: Level05_FileHandling_LINQ_Async
File Name: Program202_ReadTextFile.cs

Description: Creates a sample text file and reads its content.

Sample Input:
No input

Example Output:
File Content: Hello from a C# file.

Explanation: File.ReadAllText loads the complete contents of a text file into a string.
*/
using System;
using System.IO;

class Program202_ReadTextFile
{
    static void Main()
    {
        File.WriteAllText("sample.txt", "Hello from a C# file.");
        string content = File.ReadAllText("sample.txt");
        Console.WriteLine($"File Content: {content}");
    }
}

