/*
Program 008: Remainder Calculator
Level: Level 01 - Basics
Folder: Level01_Basics
File Name: Program008_RemainderCalculator.cs

Description: Calculates the remainder after integer division.

Sample Input:
29
5

Example Output:
Remainder = 4

Explanation: The modulus operator (%) returns the remainder of a division operation.
*/
using System;

class Program008_RemainderCalculator
{
    static void Main()
    {
        Console.Write("Enter dividend: ");
        int dividend = int.Parse(Console.ReadLine() ?? "0");
        Console.Write("Enter divisor: ");
        int divisor = int.Parse(Console.ReadLine() ?? "1");
        Console.WriteLine($"Remainder = {dividend % divisor}");
    }
}

