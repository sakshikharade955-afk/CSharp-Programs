/*
Program 127: Object Initializer Demo
Level: Level 03 - OOP
Folder: Level03_OOP
File Name: Program127_ObjectInitializerDemo.cs

Description: Creates an object using object initializer syntax.

Sample Input:
No input

Example Output:
Laptop costs 55000.00

Explanation: Object initializers assign property values at creation time.
*/
using System;

class InventoryItem127
{
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }
}

class Program127_ObjectInitializerDemo
{
    static void Main()
    {
        InventoryItem127 item = new InventoryItem127 { Name = "Laptop", Price = 55000 };
        Console.WriteLine($"{item.Name} costs {item.Price:F2}");
    }
}

