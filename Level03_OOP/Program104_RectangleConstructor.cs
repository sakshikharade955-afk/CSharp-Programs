/*
Program 104: Rectangle Constructor
Level: Level 03 - OOP
Folder: Level03_OOP
File Name: Program104_RectangleConstructor.cs

Description: Initializes a rectangle object using a constructor.

Sample Input:
8
5

Example Output:
Area = 40

Explanation: A constructor sets required object values when the object is created.
*/
using System;

class Rectangle104
{
    private readonly double length;
    private readonly double width;

    public Rectangle104(double length, double width)
    {
        this.length = length;
        this.width = width;
    }

    public double Area()
    {
        return length * width;
    }
}

class Program104_RectangleConstructor
{
    static void Main()
    {
        Console.Write("Enter length: ");
        double length = double.Parse(Console.ReadLine() ?? "0");
        Console.Write("Enter width: ");
        double width = double.Parse(Console.ReadLine() ?? "0");
        Rectangle104 rectangle = new Rectangle104(length, width);
        Console.WriteLine($"Area = {rectangle.Area()}");
    }
}

