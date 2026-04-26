/*
Program 250: Async Report Generator
Level: Level 05 - File Handling, LINQ & Async
Folder: Level05_FileHandling_LINQ_Async
File Name: Program250_AsyncReportGenerator.cs

Description: Generates a small text report asynchronously from in-memory sales data.

Sample Input:
No input

Example Output:
Report generated: sales-report.txt

Explanation: LINQ summarizes sales data, and async file writing saves the report without blocking.
*/
using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

class Sale250
{
    public string Region { get; set; } = string.Empty;
    public decimal Amount { get; set; }
}

class Program250_AsyncReportGenerator
{
    static async Task Main()
    {
        Sale250[] sales =
        {
            new Sale250 { Region = "West", Amount = 1200 },
            new Sale250 { Region = "East", Amount = 900 },
            new Sale250 { Region = "West", Amount = 800 }
        };

        var lines = sales
            .GroupBy(sale => sale.Region)
            .Select(group => $"{group.Key}: {group.Sum(sale => sale.Amount):F2}");

        await File.WriteAllLinesAsync("sales-report.txt", lines);
        Console.WriteLine("Report generated: sales-report.txt");
    }
}

