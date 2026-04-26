/*
Program 003: Read and Greet User
Level: Level 01 - Basics
Folder: Level01_Basics
File Name: Program003_ReadAndGreetUser.cs

Description: Reads a user's name and prints a personalized greeting.

Sample Input:
Maya

Example Output:
Hello, Maya! Welcome to C#.

Explanation: Console.ReadLine captures keyboard input, and string interpolation inserts it into output text.
*/
using System;

class Program003_ReadAndGreetUser
{
    static void Main()
    {
        Console.Write("Enter your name: ");
        string name = Console.ReadLine() ?? string.Empty;
        Console.WriteLine($"Hello, {name}! Welcome to C#.");
    }
}

