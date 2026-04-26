/*
Program 266: Sales Report Generator
Level: Level 06 - Advanced Projects
Folder: Level06_AdvancedProjects
File Name: Program266_SalesReportGenerator.cs

Description: Generates a text sales report file from transaction data.

Sample Input:
No input

Example Output:
sales-summary.txt generated.

Explanation: LINQ summarizes data, and File.WriteAllLines saves the report.
*/
using System;
using System.IO;
using System.Linq;

class Program266_SalesReportGenerator
{
    static void Main()
    {
        var sales = new[]
        {
            new { Product = "Laptop", Amount = 50000m },
            new { Product = "Mouse", Amount = 1000m },
            new { Product = "Laptop", Amount = 45000m }
        };

        var report = sales.GroupBy(sale => sale.Product)
            .Select(group => $"{group.Key}: {group.Sum(sale => sale.Amount):F2}");

        File.WriteAllLines("sales-summary.txt", report);
        Console.WriteLine("sales-summary.txt generated.");
    }
}

