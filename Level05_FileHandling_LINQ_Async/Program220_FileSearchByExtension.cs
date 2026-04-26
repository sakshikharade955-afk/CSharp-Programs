/*
Program 220: File Search By Extension
Level: Level 05 - File Handling, LINQ & Async
Folder: Level05_FileHandling_LINQ_Async
File Name: Program220_FileSearchByExtension.cs

Description: Searches a directory for files with a specific extension.

Sample Input:
.cs

Example Output:
Found Files:
Program.cs

Explanation: Directory.GetFiles can search using wildcard patterns built from an extension.
*/
using System;
using System.IO;

class Program220_FileSearchByExtension
{
    static void Main()
    {
        Directory.CreateDirectory("SearchDemo");
        File.WriteAllText(Path.Combine("SearchDemo", "Program.cs"), "class Demo {}");
        File.WriteAllText(Path.Combine("SearchDemo", "readme.md"), "# Demo");

        Console.Write("Enter extension: ");
        string extension = Console.ReadLine() ?? ".txt";
        Console.WriteLine("Found Files:");
        foreach (string file in Directory.GetFiles("SearchDemo", "*" + extension))
            Console.WriteLine(Path.GetFileName(file));
    }
}

