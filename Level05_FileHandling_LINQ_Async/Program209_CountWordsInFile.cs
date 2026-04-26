/*
Program 209: Count Words in File
Level: Level 05 - File Handling, LINQ & Async
Folder: Level05_FileHandling_LINQ_Async
File Name: Program209_CountWordsInFile.cs

Description: Counts words in a text file.

Sample Input:
No input

Example Output:
Word Count = 6

Explanation: Text is split on whitespace characters and empty entries are ignored.
*/
using System;
using System.IO;

class Program209_CountWordsInFile
{
    static void Main()
    {
        File.WriteAllText("words.txt", "C# makes file handling clear and useful.");
        string content = File.ReadAllText("words.txt");
        string[] words = content.Split(new[] { ' ', '\t', '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
        Console.WriteLine($"Word Count = {words.Length}");
    }
}

