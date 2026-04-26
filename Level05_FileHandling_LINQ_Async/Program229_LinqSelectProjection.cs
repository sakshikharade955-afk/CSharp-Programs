/*
Program 229: LINQ Select Projection
Level: Level 05 - File Handling, LINQ & Async
Folder: Level05_FileHandling_LINQ_Async
File Name: Program229_LinqSelectProjection.cs

Description: Projects product objects into display strings.

Sample Input:
No input

Example Output:
Pen - 20.00
Notebook - 75.00

Explanation: Select transforms each object into another shape or value.
*/
using System;
using System.Collections.Generic;
using System.Linq;

class Product229
{
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }
}

class Program229_LinqSelectProjection
{
    static void Main()
    {
        List<Product229> products = new List<Product229>
        {
            new Product229 { Name = "Pen", Price = 20 },
            new Product229 { Name = "Notebook", Price = 75 }
        };

        var labels = products.Select(product => $"{product.Name} - {product.Price:F2}");
        foreach (string label in labels)
            Console.WriteLine(label);
    }
}

