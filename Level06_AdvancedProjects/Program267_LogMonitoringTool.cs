/*
Program 267: Log Monitoring Tool
Level: Level 06 - Advanced Projects
Folder: Level06_AdvancedProjects
File Name: Program267_LogMonitoringTool.cs

Description: Scans a log file and reports warning and error counts.

Sample Input:
No input

Example Output:
Warnings = 1
Errors = 2

Explanation: Log lines are filtered by prefix to summarize operational health.
*/
using System;
using System.IO;
using System.Linq;

class Program267_LogMonitoringTool
{
    static void Main()
    {
        File.WriteAllLines("monitor.log", new[] { "INFO Start", "ERROR Failed", "WARN Slow", "ERROR Timeout" });
        string[] lines = File.ReadAllLines("monitor.log");
        Console.WriteLine($"Warnings = {lines.Count(line => line.StartsWith("WARN"))}");
        Console.WriteLine($"Errors = {lines.Count(line => line.StartsWith("ERROR"))}");
    }
}

