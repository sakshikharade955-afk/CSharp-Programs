/*
Program 219: Log Error Filter
Level: Level 05 - File Handling, LINQ & Async
Folder: Level05_FileHandling_LINQ_Async
File Name: Program219_LogErrorFilter.cs

Description: Filters error lines from a log file.

Sample Input:
No input

Example Output:
ERROR: Payment failed
ERROR: Timeout

Explanation: LINQ Where selects only lines that contain a chosen keyword.
*/
using System;
using System.IO;
using System.Linq;

class Program219_LogErrorFilter
{
    static void Main()
    {
        File.WriteAllLines("app.log", new[] { "INFO: Started", "ERROR: Payment failed", "WARN: Retry", "ERROR: Timeout" });
        var errors = File.ReadLines("app.log").Where(line => line.StartsWith("ERROR:"));

        foreach (string error in errors)
            Console.WriteLine(error);
    }
}

