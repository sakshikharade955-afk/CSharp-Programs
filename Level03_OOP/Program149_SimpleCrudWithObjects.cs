/*
Program 149: Simple CRUD with Objects
Level: Level 03 - OOP
Folder: Level03_OOP
File Name: Program149_SimpleCrudWithObjects.cs

Description: Demonstrates create, read, update, and delete operations on an in-memory object list.

Sample Input:
No input

Example Output:
Created: Notebook
Updated: Premium Notebook
Deleted item count: 0

Explanation: A list of objects can represent a small in-memory collection for CRUD-style operations.
*/
using System;
using System.Collections.Generic;

class CrudItem149
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
}

class Program149_SimpleCrudWithObjects
{
    static void Main()
    {
        List<CrudItem149> items = new List<CrudItem149>();
        CrudItem149 item = new CrudItem149 { Id = 1, Name = "Notebook" };
        items.Add(item);
        Console.WriteLine($"Created: {items[0].Name}");

        items[0].Name = "Premium Notebook";
        Console.WriteLine($"Updated: {items[0].Name}");

        items.RemoveAll(current => current.Id == 1);
        Console.WriteLine($"Deleted item count: {items.Count}");
    }
}

