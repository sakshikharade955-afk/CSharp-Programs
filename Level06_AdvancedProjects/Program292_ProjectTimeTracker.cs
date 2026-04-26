/*
Program 292: Project Time Tracker
Level: Level 06 - Advanced Projects
Folder: Level06_AdvancedProjects
File Name: Program292_ProjectTimeTracker.cs

Description: Summarizes hours worked by project.

Sample Input:
No input

Example Output:
Website = 6.50 hours
API = 4.00 hours

Explanation: Time entries are grouped by project and summed.
*/
using System;
using System.Collections.Generic;
using System.Linq;

class TimeEntry292
{
    public string Project { get; set; } = string.Empty;
    public double Hours { get; set; }
}

class Program292_ProjectTimeTracker
{
    static void Main()
    {
        List<TimeEntry292> entries = new List<TimeEntry292>
        {
            new TimeEntry292 { Project = "Website", Hours = 2.5 },
            new TimeEntry292 { Project = "API", Hours = 4 },
            new TimeEntry292 { Project = "Website", Hours = 4 }
        };

        foreach (var group in entries.GroupBy(entry => entry.Project))
            Console.WriteLine($"{group.Key} = {group.Sum(entry => entry.Hours):F2} hours");
    }
}

