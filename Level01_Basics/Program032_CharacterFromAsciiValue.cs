/*
Program 032: Character from ASCII Value
Level: Level 01 - Basics
Folder: Level01_Basics
File Name: Program032_CharacterFromAsciiValue.cs

Description: Reads a numeric character code and displays the matching character.

Sample Input:
66

Example Output:
Character = B

Explanation: Casting an integer to char converts a numeric code into its character representation.
*/
using System;

class Program032_CharacterFromAsciiValue
{
    static void Main()
    {
        Console.Write("Enter character code: ");
        int code = int.Parse(Console.ReadLine() ?? "0");
        Console.WriteLine($"Character = {(char)code}");
    }
}

