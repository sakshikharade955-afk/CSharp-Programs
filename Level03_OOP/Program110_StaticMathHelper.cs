/*
Program 110: Static Math Helper
Level: Level 03 - OOP
Folder: Level03_OOP
File Name: Program110_StaticMathHelper.cs

Description: Uses a static helper class to calculate square and cube values.

Sample Input:
4

Example Output:
Square = 16
Cube = 64

Explanation: Static helper methods can be called without creating an object.
*/
using System;

static class MathHelper110
{
    public static int Square(int number) => number * number;
    public static int Cube(int number) => number * number * number;
}

class Program110_StaticMathHelper
{
    static void Main()
    {
        Console.Write("Enter a number: ");
        int number = int.Parse(Console.ReadLine() ?? "0");
        Console.WriteLine($"Square = {MathHelper110.Square(number)}");
        Console.WriteLine($"Cube = {MathHelper110.Cube(number)}");
    }
}

