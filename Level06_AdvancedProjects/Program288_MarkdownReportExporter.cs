/*
Program 288: Markdown Report Exporter
Level: Level 06 - Advanced Projects
Folder: Level06_AdvancedProjects
File Name: Program288_MarkdownReportExporter.cs

Description: Exports project status data to a Markdown report.

Sample Input:
No input

Example Output:
status-report.md exported.

Explanation: Markdown is plain text, so reports can be generated with string lines and file writing.
*/
using System;
using System.IO;

class Program288_MarkdownReportExporter
{
    static void Main()
    {
        string[] lines =
        {
            "# Status Report",
            "",
            "| Item | Status |",
            "| --- | --- |",
            "| Build | Passing |",
            "| Tests | Pending |"
        };

        File.WriteAllLines("status-report.md", lines);
        Console.WriteLine("status-report.md exported.");
    }
}

