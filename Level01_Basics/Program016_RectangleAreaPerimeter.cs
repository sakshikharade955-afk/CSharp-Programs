/*
Program 016: Rectangle Area and Perimeter
Level: Level 01 - Basics
Folder: Level01_Basics
File Name: Program016_RectangleAreaPerimeter.cs

Description: Calculates area and perimeter from a rectangle's length and width.

Sample Input:
12
5

Example Output:
Area = 60
Perimeter = 34

Explanation: Area multiplies length by width, while perimeter doubles their sum.
*/
using System;

class Program016_RectangleAreaPerimeter
{
    static void Main()
    {
        Console.Write("Enter length: ");
        double length = double.Parse(Console.ReadLine() ?? "0");
        Console.Write("Enter width: ");
        double width = double.Parse(Console.ReadLine() ?? "0");

        Console.WriteLine($"Area = {length * width}");
        Console.WriteLine($"Perimeter = {2 * (length + width)}");
    }
}

