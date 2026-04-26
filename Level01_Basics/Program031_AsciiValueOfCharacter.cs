/*
Program 031: ASCII Value of Character
Level: Level 01 - Basics
Folder: Level01_Basics
File Name: Program031_AsciiValueOfCharacter.cs

Description: Reads a character and displays its numeric ASCII/Unicode value.

Sample Input:
A

Example Output:
Value = 65

Explanation: Casting a char to int reveals the character code stored by C#.
*/
using System;

class Program031_AsciiValueOfCharacter
{
    static void Main()
    {
        Console.Write("Enter a character: ");
        char character = char.Parse(Console.ReadLine() ?? " ");
        Console.WriteLine($"Value = {(int)character}");
    }
}

