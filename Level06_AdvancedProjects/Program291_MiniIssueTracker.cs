/*
Program 291: Mini Issue Tracker
Level: Level 06 - Advanced Projects
Folder: Level06_AdvancedProjects
File Name: Program291_MiniIssueTracker.cs

Description: Tracks software issues and filters open items.

Sample Input:
No input

Example Output:
Open Issues:
Login bug
Report export error

Explanation: Issue records are filtered by status to create a practical tracker view.
*/
using System;
using System.Collections.Generic;
using System.Linq;

class Issue291
{
    public string Title { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
}

class Program291_MiniIssueTracker
{
    static void Main()
    {
        List<Issue291> issues = new List<Issue291>
        {
            new Issue291 { Title = "Login bug", Status = "Open" },
            new Issue291 { Title = "UI polish", Status = "Closed" },
            new Issue291 { Title = "Report export error", Status = "Open" }
        };

        Console.WriteLine("Open Issues:");
        foreach (Issue291 issue in issues.Where(issue => issue.Status == "Open"))
            Console.WriteLine(issue.Title);
    }
}

