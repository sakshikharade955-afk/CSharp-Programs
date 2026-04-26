/*
Program 006: Multiply Two Numbers
Level: Level 01 - Basics
Folder: Level01_Basics
File Name: Program006_MultiplyTwoNumbers.cs

Description: Reads two numbers and displays their product.

Sample Input:
7
8

Example Output:
Product = 56

Explanation: The multiplication operator calculates the product of two numeric values.
*/
using System;

class Program006_MultiplyTwoNumbers
{
    static void Main()
    {
        Console.Write("Enter first number: ");
        int first = int.Parse(Console.ReadLine() ?? "0");
        Console.Write("Enter second number: ");
        int second = int.Parse(Console.ReadLine() ?? "0");
        Console.WriteLine($"Product = {first * second}");
    }
}

