/*
Program 034: String Length Finder
Level: Level 01 - Basics
Folder: Level01_Basics
File Name: Program034_StringLengthFinder.cs

Description: Reads text and displays the number of characters it contains.

Sample Input:
Learning

Example Output:
Length = 8

Explanation: The Length property returns the number of characters in a string.
*/
using System;

class Program034_StringLengthFinder
{
    static void Main()
    {
        Console.Write("Enter text: ");
        string text = Console.ReadLine() ?? string.Empty;
        Console.WriteLine($"Length = {text.Length}");
    }
}

