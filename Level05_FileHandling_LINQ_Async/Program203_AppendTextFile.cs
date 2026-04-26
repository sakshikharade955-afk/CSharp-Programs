/*
Program 203: Append Text File
Level: Level 05 - File Handling, LINQ & Async
Folder: Level05_FileHandling_LINQ_Async
File Name: Program203_AppendTextFile.cs

Description: Appends a new line to an existing text file.

Sample Input:
Second entry

Example Output:
Line appended to log.txt

Explanation: File.AppendAllText adds content to the end of a file without removing existing text.
*/
using System;
using System.IO;

class Program203_AppendTextFile
{
    static void Main()
    {
        File.WriteAllText("log.txt", "First entry" + Environment.NewLine);
        Console.Write("Enter line to append: ");
        string line = Console.ReadLine() ?? string.Empty;
        File.AppendAllText("log.txt", line + Environment.NewLine);
        Console.WriteLine("Line appended to log.txt");
    }
}

