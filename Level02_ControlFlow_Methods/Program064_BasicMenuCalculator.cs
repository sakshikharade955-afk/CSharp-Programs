/*
Program 064: Basic Menu Calculator
Level: Level 02 - Control Flow & Methods
Folder: Level02_ControlFlow_Methods
File Name: Program064_BasicMenuCalculator.cs

Description: Performs one arithmetic operation selected from a menu.

Sample Input:
10
5
3

Example Output:
Result = 50

Explanation: A switch statement runs only the operation chosen by the user.
*/
using System;

class Program064_BasicMenuCalculator
{
    static void Main()
    {
        Console.Write("Enter first number: ");
        double first = double.Parse(Console.ReadLine() ?? "0");
        Console.Write("Enter second number: ");
        double second = double.Parse(Console.ReadLine() ?? "0");
        Console.WriteLine("1. Add  2. Subtract  3. Multiply  4. Divide");
        Console.Write("Choose operation: ");
        int choice = int.Parse(Console.ReadLine() ?? "0");

        switch (choice)
        {
            case 1:
                Console.WriteLine($"Result = {first + second}");
                break;
            case 2:
                Console.WriteLine($"Result = {first - second}");
                break;
            case 3:
                Console.WriteLine($"Result = {first * second}");
                break;
            case 4:
                Console.WriteLine(second == 0 ? "Cannot divide by zero." : $"Result = {first / second:F2}");
                break;
            default:
                Console.WriteLine("Invalid operation.");
                break;
        }
    }
}

