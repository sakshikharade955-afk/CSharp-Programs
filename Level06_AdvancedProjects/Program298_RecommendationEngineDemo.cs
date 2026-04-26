/*
Program 298: Recommendation Engine Demo
Level: Level 06 - Advanced Projects
Folder: Level06_AdvancedProjects
File Name: Program298_RecommendationEngineDemo.cs

Description: Recommends products based on a selected category.

Sample Input:
No input

Example Output:
Recommended: Keyboard, Mouse

Explanation: Product filtering by category is a simple recommendation strategy.
*/
using System;
using System.Collections.Generic;
using System.Linq;

class Product298
{
    public string Name { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
}

class Program298_RecommendationEngineDemo
{
    static void Main()
    {
        List<Product298> products = new List<Product298>
        {
            new Product298 { Name = "Keyboard", Category = "Accessories" },
            new Product298 { Name = "Mouse", Category = "Accessories" },
            new Product298 { Name = "Monitor", Category = "Display" }
        };

        var recommended = products.Where(product => product.Category == "Accessories").Select(product => product.Name);
        Console.WriteLine("Recommended: " + string.Join(", ", recommended));
    }
}

