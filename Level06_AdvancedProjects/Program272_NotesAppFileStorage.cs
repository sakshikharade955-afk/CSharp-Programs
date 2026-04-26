/*
Program 272: Notes App File Storage
Level: Level 06 - Advanced Projects
Folder: Level06_AdvancedProjects
File Name: Program272_NotesAppFileStorage.cs

Description: Saves notes to files and lists saved note titles.

Sample Input:
No input

Example Output:
Saved Notes:
meeting.txt
ideas.txt

Explanation: Each note is represented as a separate text file in a notes folder.
*/
using System;
using System.IO;

class Program272_NotesAppFileStorage
{
    static void Main()
    {
        Directory.CreateDirectory("Notes");
        File.WriteAllText(Path.Combine("Notes", "meeting.txt"), "Discuss roadmap");
        File.WriteAllText(Path.Combine("Notes", "ideas.txt"), "Build more C# projects");

        Console.WriteLine("Saved Notes:");
        foreach (string file in Directory.GetFiles("Notes", "*.txt"))
            Console.WriteLine(Path.GetFileName(file));
    }
}

