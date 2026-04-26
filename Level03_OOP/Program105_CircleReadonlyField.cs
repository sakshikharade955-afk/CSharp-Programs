/*
Program 105: Circle Readonly Field
Level: Level 03 - OOP
Folder: Level03_OOP
File Name: Program105_CircleReadonlyField.cs

Description: Uses readonly fields to calculate circle area and circumference.

Sample Input:
7

Example Output:
Area = 153.94
Circumference = 43.98

Explanation: Readonly fields can be assigned in the constructor and then protected from later changes.
*/
using System;

class Circle105
{
    private readonly double radius;

    public Circle105(double radius)
    {
        this.radius = radius;
    }

    public double Area() => Math.PI * radius * radius;
    public double Circumference() => 2 * Math.PI * radius;
}

class Program105_CircleReadonlyField
{
    static void Main()
    {
        Console.Write("Enter radius: ");
        double radius = double.Parse(Console.ReadLine() ?? "0");
        Circle105 circle = new Circle105(radius);
        Console.WriteLine($"Area = {circle.Area():F2}");
        Console.WriteLine($"Circumference = {circle.Circumference():F2}");
    }
}

