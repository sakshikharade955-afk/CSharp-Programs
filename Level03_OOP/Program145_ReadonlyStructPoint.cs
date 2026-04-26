/*
Program 145: Readonly Struct Point
Level: Level 03 - OOP
Folder: Level03_OOP
File Name: Program145_ReadonlyStructPoint.cs

Description: Uses a readonly struct to represent a 2D point.

Sample Input:
3
4

Example Output:
Distance from Origin = 5.00

Explanation: A readonly struct is useful for small immutable value types.
*/
using System;

readonly struct Point145
{
    public double X { get; }
    public double Y { get; }

    public Point145(double x, double y)
    {
        X = x;
        Y = y;
    }

    public double DistanceFromOrigin() => Math.Sqrt(X * X + Y * Y);
}

class Program145_ReadonlyStructPoint
{
    static void Main()
    {
        Console.Write("Enter x: ");
        double x = double.Parse(Console.ReadLine() ?? "0");
        Console.Write("Enter y: ");
        double y = double.Parse(Console.ReadLine() ?? "0");
        Point145 point = new Point145(x, y);
        Console.WriteLine($"Distance from Origin = {point.DistanceFromOrigin():F2}");
    }
}

