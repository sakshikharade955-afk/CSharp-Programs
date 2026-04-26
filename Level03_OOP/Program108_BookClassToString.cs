/*
Program 108: Book Class ToString
Level: Level 03 - OOP
Folder: Level03_OOP
File Name: Program108_BookClassToString.cs

Description: Overrides ToString to format book details.

Sample Input:
Clean Code
Robert Martin
2008

Example Output:
Clean Code by Robert Martin (2008)

Explanation: ToString customizes how an object is represented as text.
*/
using System;

class Book108
{
    public string Title { get; set; } = string.Empty;
    public string Author { get; set; } = string.Empty;
    public int Year { get; set; }

    public override string ToString()
    {
        return $"{Title} by {Author} ({Year})";
    }
}

class Program108_BookClassToString
{
    static void Main()
    {
        Book108 book = new Book108();
        Console.Write("Enter title: ");
        book.Title = Console.ReadLine() ?? string.Empty;
        Console.Write("Enter author: ");
        book.Author = Console.ReadLine() ?? string.Empty;
        Console.Write("Enter year: ");
        book.Year = int.Parse(Console.ReadLine() ?? "0");
        Console.WriteLine(book);
    }
}

