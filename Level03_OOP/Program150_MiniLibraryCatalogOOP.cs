/*
Program 150: Mini Library Catalog OOP
Level: Level 03 - OOP
Folder: Level03_OOP
File Name: Program150_MiniLibraryCatalogOOP.cs

Description: Builds a small library catalog using classes and object collections.

Sample Input:
No input

Example Output:
Library Catalog
1. C# Fundamentals by A. Writer
2. OOP in Practice by B. Mentor

Explanation: The catalog class manages a collection of book objects and displays them together.
*/
using System;
using System.Collections.Generic;

class CatalogBook150
{
    public string Title { get; }
    public string Author { get; }

    public CatalogBook150(string title, string author)
    {
        Title = title;
        Author = author;
    }
}

class LibraryCatalog150
{
    private readonly List<CatalogBook150> books = new List<CatalogBook150>();

    public void AddBook(CatalogBook150 book)
    {
        books.Add(book);
    }

    public void Display()
    {
        Console.WriteLine("Library Catalog");
        for (int i = 0; i < books.Count; i++)
            Console.WriteLine($"{i + 1}. {books[i].Title} by {books[i].Author}");
    }
}

class Program150_MiniLibraryCatalogOOP
{
    static void Main()
    {
        LibraryCatalog150 catalog = new LibraryCatalog150();
        catalog.AddBook(new CatalogBook150("C# Fundamentals", "A. Writer"));
        catalog.AddBook(new CatalogBook150("OOP in Practice", "B. Mentor"));
        catalog.Display();
    }
}

