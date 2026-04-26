/*
Program 033: Uppercase Lowercase Converter
Level: Level 01 - Basics
Folder: Level01_Basics
File Name: Program033_UppercaseLowercaseConverter.cs

Description: Converts a word to uppercase and lowercase.

Sample Input:
CSharp

Example Output:
Uppercase = CSHARP
Lowercase = csharp

Explanation: String methods ToUpper and ToLower create differently cased versions of the same text.
*/
using System;

class Program033_UppercaseLowercaseConverter
{
    static void Main()
    {
        Console.Write("Enter a word: ");
        string word = Console.ReadLine() ?? string.Empty;
        Console.WriteLine($"Uppercase = {word.ToUpper()}");
        Console.WriteLine($"Lowercase = {word.ToLower()}");
    }
}

