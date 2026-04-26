/*
Program 251: File Manager
Level: Level 06 - Advanced Projects
Folder: Level06_AdvancedProjects
File Name: Program251_FileManager.cs

Description: Implements a mini file manager that creates, lists, reads, renames, and deletes demo files.

Sample Input:
No input

Example Output:
Created notes.txt
Files: notes.txt
Read: File manager demo
Renamed to archive.txt
Deleted archive.txt

Explanation: This project combines File, Directory, and Path APIs into a practical workflow.
*/
using System;
using System.IO;
using System.Linq;

class Program251_FileManager
{
    static void Main()
    {
        string folder = "FileManagerWorkspace";
        Directory.CreateDirectory(folder);
        string notesPath = Path.Combine(folder, "notes.txt");
        string archivePath = Path.Combine(folder, "archive.txt");

        File.WriteAllText(notesPath, "File manager demo");
        Console.WriteLine("Created notes.txt");

        Console.WriteLine("Files: " + string.Join(", ", Directory.GetFiles(folder).Select(Path.GetFileName)));
        Console.WriteLine("Read: " + File.ReadAllText(notesPath));

        if (File.Exists(archivePath))
            File.Delete(archivePath);
        File.Move(notesPath, archivePath);
        Console.WriteLine("Renamed to archive.txt");

        File.Delete(archivePath);
        Console.WriteLine("Deleted archive.txt");
    }
}

