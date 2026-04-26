/*
Program 261: Inventory Management System
Level: Level 06 - Advanced Projects
Folder: Level06_AdvancedProjects
File Name: Program261_InventoryManagementSystem.cs

Description: Tracks inventory items and calculates total stock value.

Sample Input:
No input

Example Output:
Items = 2
Total Value = 17500.00

Explanation: Product objects are stored in a list and summarized with LINQ.
*/
using System;
using System.Collections.Generic;
using System.Linq;

class InventoryProduct261
{
    public string Name { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
}

class Program261_InventoryManagementSystem
{
    static void Main()
    {
        List<InventoryProduct261> products = new List<InventoryProduct261>
        {
            new InventoryProduct261 { Name = "Keyboard", Quantity = 10, UnitPrice = 1000 },
            new InventoryProduct261 { Name = "Mouse", Quantity = 15, UnitPrice = 500 }
        };

        decimal totalValue = products.Sum(product => product.Quantity * product.UnitPrice);
        Console.WriteLine($"Items = {products.Count}");
        Console.WriteLine($"Total Value = {totalValue:F2}");
    }
}

