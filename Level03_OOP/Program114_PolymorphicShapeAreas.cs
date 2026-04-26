/*
Program 114: Polymorphic Shape Areas
Level: Level 03 - OOP
Folder: Level03_OOP
File Name: Program114_PolymorphicShapeAreas.cs

Description: Calculates areas using polymorphic shape objects.

Sample Input:
No input

Example Output:
Circle Area = 78.54
Square Area = 25.00

Explanation: Different derived classes implement the same Area method in different ways.
*/
using System;

abstract class Shape114
{
    public abstract double Area();
}

class Circle114 : Shape114
{
    private readonly double radius;

    public Circle114(double radius)
    {
        this.radius = radius;
    }

    public override double Area() => Math.PI * radius * radius;
}

class Square114 : Shape114
{
    private readonly double side;

    public Square114(double side)
    {
        this.side = side;
    }

    public override double Area() => side * side;
}

class Program114_PolymorphicShapeAreas
{
    static void Main()
    {
        Shape114 circle = new Circle114(5);
        Shape114 square = new Square114(5);
        Console.WriteLine($"Circle Area = {circle.Area():F2}");
        Console.WriteLine($"Square Area = {square.Area():F2}");
    }
}

