/*
Program 040: Power Calculator
Level: Level 01 - Basics
Folder: Level01_Basics
File Name: Program040_PowerCalculator.cs

Description: Calculates a base value raised to a given exponent.

Sample Input:
2
5

Example Output:
Result = 32

Explanation: Math.Pow handles exponent calculations for numeric values.
*/
using System;

class Program040_PowerCalculator
{
    static void Main()
    {
        Console.Write("Enter base value: ");
        double baseValue = double.Parse(Console.ReadLine() ?? "0");
        Console.Write("Enter exponent: ");
        double exponent = double.Parse(Console.ReadLine() ?? "0");
        Console.WriteLine($"Result = {Math.Pow(baseValue, exponent)}");
    }
}

