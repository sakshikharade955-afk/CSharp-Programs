/*
Program 037: Full Name Formatter
Level: Level 01 - Basics
Folder: Level01_Basics
File Name: Program037_FullNameFormatter.cs

Description: Formats first, middle, and last names into a full display name.

Sample Input:
Sara
Lee
Morgan

Example Output:
Full Name = Morgan, Sara Lee

Explanation: String interpolation can arrange input values into a preferred display format.
*/
using System;

class Program037_FullNameFormatter
{
    static void Main()
    {
        Console.Write("Enter first name: ");
        string firstName = Console.ReadLine() ?? string.Empty;
        Console.Write("Enter middle name: ");
        string middleName = Console.ReadLine() ?? string.Empty;
        Console.Write("Enter last name: ");
        string lastName = Console.ReadLine() ?? string.Empty;
        Console.WriteLine($"Full Name = {lastName}, {firstName} {middleName}");
    }
}

