/*
Program 018: Square Area and Perimeter
Level: Level 01 - Basics
Folder: Level01_Basics
File Name: Program018_SquareAreaPerimeter.cs

Description: Calculates the area and perimeter of a square.

Sample Input:
9

Example Output:
Area = 81
Perimeter = 36

Explanation: A square has four equal sides, so formulas use the same side value.
*/
using System;

class Program018_SquareAreaPerimeter
{
    static void Main()
    {
        Console.Write("Enter side length: ");
        double side = double.Parse(Console.ReadLine() ?? "0");
        Console.WriteLine($"Area = {side * side}");
        Console.WriteLine($"Perimeter = {4 * side}");
    }
}

