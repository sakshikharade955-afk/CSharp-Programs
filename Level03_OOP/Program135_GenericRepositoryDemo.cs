/*
Program 135: Generic Repository Demo
Level: Level 03 - OOP
Folder: Level03_OOP
File Name: Program135_GenericRepositoryDemo.cs

Description: Demonstrates a small generic repository for storing items.

Sample Input:
No input

Example Output:
Repository Count = 2

Explanation: A generic repository can store items of one chosen type while reusing the same class design.
*/
using System;
using System.Collections.Generic;

class Repository135<T>
{
    private readonly List<T> items = new List<T>();

    public void Add(T item)
    {
        items.Add(item);
    }

    public int Count => items.Count;
}

class Program135_GenericRepositoryDemo
{
    static void Main()
    {
        Repository135<string> repository = new Repository135<string>();
        repository.Add("First");
        repository.Add("Second");
        Console.WriteLine($"Repository Count = {repository.Count}");
    }
}

