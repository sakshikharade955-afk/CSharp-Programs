/*
Program 036: Initials Generator
Level: Level 01 - Basics
Folder: Level01_Basics
File Name: Program036_InitialsGenerator.cs

Description: Creates initials from a first name and last name.

Sample Input:
Nina
Patel

Example Output:
Initials = N.P.

Explanation: Indexing with [0] retrieves the first character of a non-empty string.
*/
using System;

class Program036_InitialsGenerator
{
    static void Main()
    {
        Console.Write("Enter first name: ");
        string firstName = Console.ReadLine() ?? " ";
        Console.Write("Enter last name: ");
        string lastName = Console.ReadLine() ?? " ";
        Console.WriteLine($"Initials = {firstName[0]}.{lastName[0]}.");
    }
}

