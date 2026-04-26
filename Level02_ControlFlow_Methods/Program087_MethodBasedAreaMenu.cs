/*
Program 087: Method Based Area Menu
Level: Level 02 - Control Flow & Methods
Folder: Level02_ControlFlow_Methods
File Name: Program087_MethodBasedAreaMenu.cs

Description: Uses methods to calculate the area of a circle, rectangle, or triangle.

Sample Input:
2
8
5

Example Output:
Area = 40.00

Explanation: Each shape formula is separated into its own method for reuse and readability.
*/
using System;

class Program087_MethodBasedAreaMenu
{
    static double CircleArea(double radius) => Math.PI * radius * radius;
    static double RectangleArea(double length, double width) => length * width;
    static double TriangleArea(double baseLength, double height) => baseLength * height / 2;

    static void Main()
    {
        Console.WriteLine("1. Circle  2. Rectangle  3. Triangle");
        Console.Write("Choose shape: ");
        int choice = int.Parse(Console.ReadLine() ?? "0");

        if (choice == 1)
        {
            Console.Write("Enter radius: ");
            double radius = double.Parse(Console.ReadLine() ?? "0");
            Console.WriteLine($"Area = {CircleArea(radius):F2}");
        }
        else if (choice == 2)
        {
            Console.Write("Enter length: ");
            double length = double.Parse(Console.ReadLine() ?? "0");
            Console.Write("Enter width: ");
            double width = double.Parse(Console.ReadLine() ?? "0");
            Console.WriteLine($"Area = {RectangleArea(length, width):F2}");
        }
        else if (choice == 3)
        {
            Console.Write("Enter base length: ");
            double baseLength = double.Parse(Console.ReadLine() ?? "0");
            Console.Write("Enter height: ");
            double height = double.Parse(Console.ReadLine() ?? "0");
            Console.WriteLine($"Area = {TriangleArea(baseLength, height):F2}");
        }
        else
        {
            Console.WriteLine("Invalid choice.");
        }
    }
}

