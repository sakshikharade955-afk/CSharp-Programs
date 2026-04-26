/*
Program 014: Circle Area Calculator
Level: Level 01 - Basics
Folder: Level01_Basics
File Name: Program014_CircleAreaCalculator.cs

Description: Calculates the area of a circle from its radius.

Sample Input:
5

Example Output:
Area = 78.54

Explanation: Math.PI provides a precise value of pi for the area formula pi * radius squared.
*/
using System;

class Program014_CircleAreaCalculator
{
    static void Main()
    {
        Console.Write("Enter radius: ");
        double radius = double.Parse(Console.ReadLine() ?? "0");
        double area = Math.PI * radius * radius;
        Console.WriteLine($"Area = {area:F2}");
    }
}

