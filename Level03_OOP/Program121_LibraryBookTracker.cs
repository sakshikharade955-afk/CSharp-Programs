/*
Program 121: Library Book Tracker
Level: Level 03 - OOP
Folder: Level03_OOP
File Name: Program121_LibraryBookTracker.cs

Description: Tracks whether a library book is borrowed or available.

Sample Input:
The Pragmatic Programmer

Example Output:
The Pragmatic Programmer borrowed.
Available: False

Explanation: Methods update the object's state while properties expose the current result.
*/
using System;

class LibraryBook121
{
    public string Title { get; set; } = string.Empty;
    public bool IsAvailable { get; private set; } = true;

    public void Borrow()
    {
        IsAvailable = false;
        Console.WriteLine($"{Title} borrowed.");
    }
}

class Program121_LibraryBookTracker
{
    static void Main()
    {
        LibraryBook121 book = new LibraryBook121();
        Console.Write("Enter book title: ");
        book.Title = Console.ReadLine() ?? string.Empty;
        book.Borrow();
        Console.WriteLine($"Available: {book.IsAvailable}");
    }
}

