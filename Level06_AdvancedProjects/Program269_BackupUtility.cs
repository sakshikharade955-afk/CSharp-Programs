/*
Program 269: Backup Utility
Level: Level 06 - Advanced Projects
Folder: Level06_AdvancedProjects
File Name: Program269_BackupUtility.cs

Description: Copies files from a source folder to a backup folder.

Sample Input:
No input

Example Output:
Backed up files = 2

Explanation: The utility loops through source files and copies each one to the destination folder.
*/
using System;
using System.IO;

class Program269_BackupUtility
{
    static void Main()
    {
        Directory.CreateDirectory("SourceFiles");
        Directory.CreateDirectory("BackupFiles");
        File.WriteAllText(Path.Combine("SourceFiles", "a.txt"), "A");
        File.WriteAllText(Path.Combine("SourceFiles", "b.txt"), "B");

        int count = 0;
        foreach (string file in Directory.GetFiles("SourceFiles"))
        {
            File.Copy(file, Path.Combine("BackupFiles", Path.GetFileName(file)), true);
            count++;
        }

        Console.WriteLine($"Backed up files = {count}");
    }
}

