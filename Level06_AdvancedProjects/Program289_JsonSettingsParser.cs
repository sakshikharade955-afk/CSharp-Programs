/*
Program 289: JSON Settings Parser
Level: Level 06 - Advanced Projects
Folder: Level06_AdvancedProjects
File Name: Program289_JsonSettingsParser.cs

Description: Parses JSON settings into a strongly typed object.

Sample Input:
No input

Example Output:
Theme = Dark
Page Size = 25

Explanation: System.Text.Json deserializes JSON text into C# objects.
*/
using System;
using System.Text.Json;

class AppSettings289
{
    public string Theme { get; set; } = string.Empty;
    public int PageSize { get; set; }
}

class Program289_JsonSettingsParser
{
    static void Main()
    {
        string json = "{ \"Theme\": \"Dark\", \"PageSize\": 25 }";
        AppSettings289? settings = JsonSerializer.Deserialize<AppSettings289>(json);
        Console.WriteLine($"Theme = {settings?.Theme}");
        Console.WriteLine($"Page Size = {settings?.PageSize}");
    }
}

