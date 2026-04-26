/*
Program 300: Portfolio Project Summary
Level: Level 06 - Advanced Projects
Folder: Level06_AdvancedProjects
File Name: Program300_PortfolioProjectSummary.cs

Description: Summarizes all project levels in the 300-program portfolio.

Sample Input:
No input

Example Output:
Total Programs = 300
Advanced Projects = 50
Status = Portfolio complete

Explanation: The final program acts as a completion summary for the full repository.
*/
using System;
using System.Collections.Generic;
using System.Linq;

class LevelSummary300
{
    public string Name { get; set; } = string.Empty;
    public int ProgramCount { get; set; }
}

class Program300_PortfolioProjectSummary
{
    static void Main()
    {
        List<LevelSummary300> levels = new List<LevelSummary300>
        {
            new LevelSummary300 { Name = "Basics", ProgramCount = 50 },
            new LevelSummary300 { Name = "Control Flow & Methods", ProgramCount = 50 },
            new LevelSummary300 { Name = "OOP", ProgramCount = 50 },
            new LevelSummary300 { Name = "DSA", ProgramCount = 50 },
            new LevelSummary300 { Name = "File, LINQ & Async", ProgramCount = 50 },
            new LevelSummary300 { Name = "Advanced Projects", ProgramCount = 50 }
        };

        Console.WriteLine($"Total Programs = {levels.Sum(level => level.ProgramCount)}");
        Console.WriteLine($"Advanced Projects = {levels.First(level => level.Name == "Advanced Projects").ProgramCount}");
        Console.WriteLine("Status = Portfolio complete");
    }
}

