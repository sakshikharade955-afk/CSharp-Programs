/*
Program 294: Batch Image Rename Simulator
Level: Level 06 - Advanced Projects
Folder: Level06_AdvancedProjects
File Name: Program294_BatchImageRenameSimulator.cs

Description: Simulates batch-renaming image files in a folder.

Sample Input:
No input

Example Output:
Renamed files = 3

Explanation: Files are renamed with a consistent prefix and counter.
*/
using System;
using System.IO;

class Program294_BatchImageRenameSimulator
{
    static void Main()
    {
        Directory.CreateDirectory("Images");
        File.WriteAllText(Path.Combine("Images", "a.jpg"), "");
        File.WriteAllText(Path.Combine("Images", "b.jpg"), "");
        File.WriteAllText(Path.Combine("Images", "c.jpg"), "");

        int index = 1;
        foreach (string file in Directory.GetFiles("Images", "*.jpg"))
        {
            string newPath = Path.Combine("Images", $"image_{index:D3}.jpg");
            if (File.Exists(newPath))
                File.Delete(newPath);
            File.Move(file, newPath);
            index++;
        }

        Console.WriteLine($"Renamed files = {index - 1}");
    }
}

