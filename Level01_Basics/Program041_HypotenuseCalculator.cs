/*
Program 041: Hypotenuse Calculator
Level: Level 01 - Basics
Folder: Level01_Basics
File Name: Program041_HypotenuseCalculator.cs

Description: Calculates the hypotenuse of a right triangle from two perpendicular sides.

Sample Input:
3
4

Example Output:
Hypotenuse = 5.00

Explanation: The Pythagorean theorem uses the square root of sideA squared plus sideB squared.
*/
using System;

class Program041_HypotenuseCalculator
{
    static void Main()
    {
        Console.Write("Enter first side: ");
        double sideA = double.Parse(Console.ReadLine() ?? "0");
        Console.Write("Enter second side: ");
        double sideB = double.Parse(Console.ReadLine() ?? "0");
        double hypotenuse = Math.Sqrt(sideA * sideA + sideB * sideB);
        Console.WriteLine($"Hypotenuse = {hypotenuse:F2}");
    }
}

