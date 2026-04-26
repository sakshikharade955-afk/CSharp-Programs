/*
Program 015: Circle Circumference
Level: Level 01 - Basics
Folder: Level01_Basics
File Name: Program015_CircleCircumference.cs

Description: Calculates the circumference of a circle.

Sample Input:
7

Example Output:
Circumference = 43.98

Explanation: The circumference formula is 2 * pi * radius.
*/
using System;

class Program015_CircleCircumference
{
    static void Main()
    {
        Console.Write("Enter radius: ");
        double radius = double.Parse(Console.ReadLine() ?? "0");
        double circumference = 2 * Math.PI * radius;
        Console.WriteLine($"Circumference = {circumference:F2}");
    }
}

