/*
Program 286: Generic Repository Project
Level: Level 06 - Advanced Projects
Folder: Level06_AdvancedProjects
File Name: Program286_GenericRepositoryProject.cs

Description: Uses a generic repository to manage objects by identifier.

Sample Input:
No input

Example Output:
Found Product: Monitor

Explanation: A generic repository reduces repeated collection-management code.
*/
using System;
using System.Collections.Generic;
using System.Linq;

interface IEntity286
{
    int Id { get; }
}

class Product286 : IEntity286
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
}

class Repository286<T> where T : IEntity286
{
    private readonly List<T> items = new List<T>();

    public void Add(T item) => items.Add(item);
    public T? GetById(int id) => items.FirstOrDefault(item => item.Id == id);
}

class Program286_GenericRepositoryProject
{
    static void Main()
    {
        Repository286<Product286> repository = new Repository286<Product286>();
        repository.Add(new Product286 { Id = 1, Name = "Monitor" });
        Console.WriteLine($"Found Product: {repository.GetById(1)?.Name}");
    }
}

