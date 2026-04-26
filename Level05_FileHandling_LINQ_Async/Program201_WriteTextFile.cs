/*
Program 201: Write Text File
Level: Level 05 - File Handling, LINQ & Async
Folder: Level05_FileHandling_LINQ_Async
File Name: Program201_WriteTextFile.cs

Description: Writes user-provided text to a file.

Sample Input:
Learning C# file handling

Example Output:
File written: message.txt

Explanation: File.WriteAllText creates or overwrites a text file with the supplied content.
*/
using System;
using System.IO;

class Program201_WriteTextFile
{
    static void Main()
    {
        Console.Write("Enter text to save: ");
        string text = Console.ReadLine() ?? string.Empty;
        File.WriteAllText("message.txt", text);
        Console.WriteLine("File written: message.txt");
    }
}

