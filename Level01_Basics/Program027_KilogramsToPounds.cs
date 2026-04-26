/*
Program 027: Kilograms to Pounds
Level: Level 01 - Basics
Folder: Level01_Basics
File Name: Program027_KilogramsToPounds.cs

Description: Converts weight from kilograms to pounds.

Sample Input:
70

Example Output:
70.00 kg = 154.32 lb

Explanation: One kilogram is approximately 2.20462 pounds.
*/
using System;

class Program027_KilogramsToPounds
{
    static void Main()
    {
        Console.Write("Enter kilograms: ");
        double kilograms = double.Parse(Console.ReadLine() ?? "0");
        Console.WriteLine($"{kilograms:F2} kg = {kilograms * 2.20462:F2} lb");
    }
}

