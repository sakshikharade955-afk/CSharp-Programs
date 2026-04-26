/*
Program 017: Triangle Area
Level: Level 01 - Basics
Folder: Level01_Basics
File Name: Program017_TriangleArea.cs

Description: Calculates the area of a triangle using base and height.

Sample Input:
10
6

Example Output:
Area = 30.00

Explanation: The triangle area formula is one half multiplied by base and height.
*/
using System;

class Program017_TriangleArea
{
    static void Main()
    {
        Console.Write("Enter base length: ");
        double baseLength = double.Parse(Console.ReadLine() ?? "0");
        Console.Write("Enter height: ");
        double height = double.Parse(Console.ReadLine() ?? "0");
        Console.WriteLine($"Area = {0.5 * baseLength * height:F2}");
    }
}

