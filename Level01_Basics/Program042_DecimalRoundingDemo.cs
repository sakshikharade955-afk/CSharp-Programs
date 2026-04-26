/*
Program 042: Decimal Rounding Demo
Level: Level 01 - Basics
Folder: Level01_Basics
File Name: Program042_DecimalRoundingDemo.cs

Description: Rounds a decimal number to two decimal places.

Sample Input:
45.6789

Example Output:
Rounded Value = 45.68

Explanation: Math.Round returns a number rounded to the requested number of decimal places.
*/
using System;

class Program042_DecimalRoundingDemo
{
    static void Main()
    {
        Console.Write("Enter a decimal number: ");
        double value = double.Parse(Console.ReadLine() ?? "0");
        Console.WriteLine($"Rounded Value = {Math.Round(value, 2):F2}");
    }
}

