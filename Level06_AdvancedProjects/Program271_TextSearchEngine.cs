/*
Program 271: Text Search Engine
Level: Level 06 - Advanced Projects
Folder: Level06_AdvancedProjects
File Name: Program271_TextSearchEngine.cs

Description: Searches a group of text documents for a keyword.

Sample Input:
No input

Example Output:
Matches:
doc1.txt
doc3.txt

Explanation: Files are scanned and those containing the keyword are reported.
*/
using System;
using System.IO;
using System.Linq;

class Program271_TextSearchEngine
{
    static void Main()
    {
        Directory.CreateDirectory("SearchIndex");
        File.WriteAllText(Path.Combine("SearchIndex", "doc1.txt"), "C# search example");
        File.WriteAllText(Path.Combine("SearchIndex", "doc2.txt"), "LINQ query demo");
        File.WriteAllText(Path.Combine("SearchIndex", "doc3.txt"), "Advanced C# project");

        string keyword = "C#";
        var matches = Directory.GetFiles("SearchIndex")
            .Where(file => File.ReadAllText(file).Contains(keyword));

        Console.WriteLine("Matches:");
        foreach (string file in matches)
            Console.WriteLine(Path.GetFileName(file));
    }
}

