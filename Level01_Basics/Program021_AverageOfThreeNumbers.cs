/*
Program 021: Average of Three Numbers
Level: Level 01 - Basics
Folder: Level01_Basics
File Name: Program021_AverageOfThreeNumbers.cs

Description: Reads three numbers and calculates their average.

Sample Input:
80
90
85

Example Output:
Average = 85.00

Explanation: The sum of all values is divided by the number of values.
*/
using System;

class Program021_AverageOfThreeNumbers
{
    static void Main()
    {
        Console.Write("Enter first number: ");
        double first = double.Parse(Console.ReadLine() ?? "0");
        Console.Write("Enter second number: ");
        double second = double.Parse(Console.ReadLine() ?? "0");
        Console.Write("Enter third number: ");
        double third = double.Parse(Console.ReadLine() ?? "0");
        Console.WriteLine($"Average = {(first + second + third) / 3:F2}");
    }
}

