/*
Program 256: LINQ Data Analyzer
Level: Level 06 - Advanced Projects
Folder: Level06_AdvancedProjects
File Name: Program256_LINQDataAnalyzer.cs

Description: Analyzes sales data with LINQ grouping and aggregation.

Sample Input:
No input

Example Output:
East: 1500.00
West: 2000.00
Top Region: West

Explanation: LINQ groups sales by region and calculates totals for each group.
*/
using System;
using System.Collections.Generic;
using System.Linq;

class Sale256
{
    public string Region { get; set; } = string.Empty;
    public decimal Amount { get; set; }
}

class Program256_LINQDataAnalyzer
{
    static void Main()
    {
        List<Sale256> sales = new List<Sale256>
        {
            new Sale256 { Region = "East", Amount = 1000 },
            new Sale256 { Region = "West", Amount = 2000 },
            new Sale256 { Region = "East", Amount = 500 }
        };

        var totals = sales.GroupBy(sale => sale.Region)
            .Select(group => new { Region = group.Key, Total = group.Sum(sale => sale.Amount) })
            .OrderByDescending(group => group.Total)
            .ToList();

        foreach (var item in totals.OrderBy(item => item.Region))
            Console.WriteLine($"{item.Region}: {item.Total:F2}");
        Console.WriteLine($"Top Region: {totals.First().Region}");
    }
}

