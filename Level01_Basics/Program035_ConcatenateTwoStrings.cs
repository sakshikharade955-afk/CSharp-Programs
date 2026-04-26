/*
Program 035: Concatenate Two Strings
Level: Level 01 - Basics
Folder: Level01_Basics
File Name: Program035_ConcatenateTwoStrings.cs

Description: Joins two text values with a space between them.

Sample Input:
Good
Morning

Example Output:
Combined Text = Good Morning

Explanation: The plus operator can combine strings into a new string.
*/
using System;

class Program035_ConcatenateTwoStrings
{
    static void Main()
    {
        Console.Write("Enter first text: ");
        string first = Console.ReadLine() ?? string.Empty;
        Console.Write("Enter second text: ");
        string second = Console.ReadLine() ?? string.Empty;
        Console.WriteLine($"Combined Text = {first + " " + second}");
    }
}

