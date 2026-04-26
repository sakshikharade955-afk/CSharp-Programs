/*
Program 287: Configuration Loader
Level: Level 06 - Advanced Projects
Folder: Level06_AdvancedProjects
File Name: Program287_ConfigurationLoader.cs

Description: Loads application settings from a text configuration file.

Sample Input:
No input

Example Output:
AppName = PortfolioApp
MaxUsers = 100

Explanation: Key-value text settings are parsed into a dictionary for lookup.
*/
using System;
using System.Collections.Generic;
using System.IO;

class Program287_ConfigurationLoader
{
    static void Main()
    {
        File.WriteAllLines("settings.txt", new[] { "AppName=PortfolioApp", "MaxUsers=100" });
        Dictionary<string, string> settings = new Dictionary<string, string>();

        foreach (string line in File.ReadLines("settings.txt"))
        {
            string[] parts = line.Split('=');
            settings[parts[0]] = parts[1];
        }

        Console.WriteLine($"AppName = {settings["AppName"]}");
        Console.WriteLine($"MaxUsers = {settings["MaxUsers"]}");
    }
}

