/*
Program 044: BMI Calculator
Level: Level 01 - Basics
Folder: Level01_Basics
File Name: Program044_BmiCalculator.cs

Description: Calculates body mass index from weight in kilograms and height in meters.

Sample Input:
70
1.75

Example Output:
BMI = 22.86

Explanation: BMI is calculated as weight divided by the square of height.
*/
using System;

class Program044_BmiCalculator
{
    static void Main()
    {
        Console.Write("Enter weight in kilograms: ");
        double weight = double.Parse(Console.ReadLine() ?? "0");
        Console.Write("Enter height in meters: ");
        double height = double.Parse(Console.ReadLine() ?? "1");
        Console.WriteLine($"BMI = {weight / (height * height):F2}");
    }
}

