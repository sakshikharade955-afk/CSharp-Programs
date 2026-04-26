/*
Program 248: File Cleanup Old Files
Level: Level 05 - File Handling, LINQ & Async
Folder: Level05_FileHandling_LINQ_Async
File Name: Program248_FileCleanupOldFiles.cs

Description: Deletes files older than a selected number of days in a demo folder.

Sample Input:
No input

Example Output:
Deleted Files = 1

Explanation: FileInfo.LastWriteTime can be compared with a cutoff date to find old files.
*/
using System;
using System.IO;
using System.Linq;

class Program248_FileCleanupOldFiles
{
    static void Main()
    {
        Directory.CreateDirectory("CleanupDemo");
        string oldFile = Path.Combine("CleanupDemo", "old.txt");
        string newFile = Path.Combine("CleanupDemo", "new.txt");
        File.WriteAllText(oldFile, "old");
        File.WriteAllText(newFile, "new");
        File.SetLastWriteTime(oldFile, DateTime.Now.AddDays(-10));

        DateTime cutoff = DateTime.Now.AddDays(-5);
        var oldFiles = Directory.GetFiles("CleanupDemo")
            .Select(path => new FileInfo(path))
            .Where(file => file.LastWriteTime < cutoff)
            .ToList();

        foreach (FileInfo file in oldFiles)
            file.Delete();

        Console.WriteLine($"Deleted Files = {oldFiles.Count}");
    }
}

