/*
Program 112: Shape Inheritance Area
Level: Level 03 - OOP
Folder: Level03_OOP
File Name: Program112_ShapeInheritanceArea.cs

Description: Uses a base Shape class and a Rectangle derived class to calculate area.

Sample Input:
6
4

Example Output:
Rectangle Area = 24

Explanation: The child class inherits dimensions and adds shape-specific behavior.
*/
using System;

class Shape112
{
    protected double Width;
    protected double Height;

    public Shape112(double width, double height)
    {
        Width = width;
        Height = height;
    }
}

class Rectangle112 : Shape112
{
    public Rectangle112(double width, double height) : base(width, height)
    {
    }

    public double Area() => Width * Height;
}

class Program112_ShapeInheritanceArea
{
    static void Main()
    {
        Console.Write("Enter width: ");
        double width = double.Parse(Console.ReadLine() ?? "0");
        Console.Write("Enter height: ");
        double height = double.Parse(Console.ReadLine() ?? "0");
        Rectangle112 rectangle = new Rectangle112(width, height);
        Console.WriteLine($"Rectangle Area = {rectangle.Area()}");
    }
}

