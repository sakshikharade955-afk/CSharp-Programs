/*
Program 009: Simple Calculator
Level: Level 01 - Basics
Folder: Level01_Basics
File Name: Program009_SimpleCalculator.cs

Description: Reads two numbers and displays addition, subtraction, multiplication, and division results.

Sample Input:
12
4

Example Output:
Add: 16
Subtract: 8
Multiply: 48
Divide: 3.00

Explanation: A single pair of inputs can be reused across several arithmetic expressions.
*/
using System;

class Program009_SimpleCalculator
{
    static void Main()
    {
        Console.Write("Enter first number: ");
        double first = double.Parse(Console.ReadLine() ?? "0");
        Console.Write("Enter second number: ");
        double second = double.Parse(Console.ReadLine() ?? "1");

        Console.WriteLine($"Add: {first + second}");
        Console.WriteLine($"Subtract: {first - second}");
        Console.WriteLine($"Multiply: {first * second}");
        Console.WriteLine($"Divide: {first / second:F2}");
    }
}

