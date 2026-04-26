/*
Program 217: Config Key Value Reader
Level: Level 05 - File Handling, LINQ & Async
Folder: Level05_FileHandling_LINQ_Async
File Name: Program217_ConfigKeyValueReader.cs

Description: Reads key-value settings from a simple config file.

Sample Input:
No input

Example Output:
Theme = Dark
PageSize = 25

Explanation: Each config line is split at the equals sign and stored in a dictionary.
*/
using System;
using System.Collections.Generic;
using System.IO;

class Program217_ConfigKeyValueReader
{
    static void Main()
    {
        File.WriteAllLines("app.config.txt", new[] { "Theme=Dark", "PageSize=25" });
        Dictionary<string, string> settings = new Dictionary<string, string>();

        foreach (string line in File.ReadLines("app.config.txt"))
        {
            string[] parts = line.Split('=');
            settings[parts[0]] = parts[1];
        }

        Console.WriteLine($"Theme = {settings["Theme"]}");
        Console.WriteLine($"PageSize = {settings["PageSize"]}");
    }
}

