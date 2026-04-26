/*
Program 144: Cloneable Document
Level: Level 03 - OOP
Folder: Level03_OOP
File Name: Program144_CloneableDocument.cs

Description: Clones a document object using ICloneable.

Sample Input:
No input

Example Output:
Original: Project Plan
Clone: Project Plan

Explanation: Cloning creates a separate object with copied values.
*/
using System;

class Document144 : ICloneable
{
    public string Title { get; set; } = string.Empty;

    public object Clone()
    {
        return new Document144 { Title = Title };
    }
}

class Program144_CloneableDocument
{
    static void Main()
    {
        Document144 original = new Document144 { Title = "Project Plan" };
        Document144 clone = (Document144)original.Clone();
        Console.WriteLine($"Original: {original.Title}");
        Console.WriteLine($"Clone: {clone.Title}");
    }
}

