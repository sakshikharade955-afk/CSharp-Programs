/*
Program 183: Recursive String Reverse
Level: Level 04 - Data Structures & Algorithms
Folder: Level04_DataStructures_Algorithms
File Name: Program183_RecursiveStringReverse.cs

Description: Reverses a string using recursion.

Sample Input:
csharp

Example Output:
Reversed = prahsc

Explanation: The recursive method moves the first character to the end after reversing the rest.
*/
using System;

class Program183_RecursiveStringReverse
{
    static string Reverse(string text)
    {
        if (text.Length <= 1)
            return text;

        return Reverse(text.Substring(1)) + text[0];
    }

    static void Main()
    {
        Console.Write("Enter text: ");
        string text = Console.ReadLine() ?? string.Empty;
        Console.WriteLine($"Reversed = {Reverse(text)}");
    }
}

