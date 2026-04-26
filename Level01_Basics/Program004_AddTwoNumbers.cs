/*
Program 004: Add Two Numbers
Level: Level 01 - Basics
Folder: Level01_Basics
File Name: Program004_AddTwoNumbers.cs

Description: Reads two integers and displays their sum.

Sample Input:
10
25

Example Output:
Sum = 35

Explanation: Input strings are converted to integers using int.Parse before addition.
*/
using System;

class Program004_AddTwoNumbers
{
    static void Main()
    {
        Console.Write("Enter first number: ");
        int first = int.Parse(Console.ReadLine() ?? "0");
        Console.Write("Enter second number: ");
        int second = int.Parse(Console.ReadLine() ?? "0");
        Console.WriteLine($"Sum = {first + second}");
    }
}

