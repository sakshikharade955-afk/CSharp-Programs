/*
Program 054: Largest of Three Numbers
Level: Level 02 - Control Flow & Methods
Folder: Level02_ControlFlow_Methods
File Name: Program054_LargestOfThreeNumbers.cs

Description: Finds the largest among three integers.

Sample Input:
15
90
44

Example Output:
Largest = 90

Explanation: Math.Max can compare values step by step to find the maximum.
*/
using System;

class Program054_LargestOfThreeNumbers
{
    static void Main()
    {
        Console.Write("Enter first number: ");
        int first = int.Parse(Console.ReadLine() ?? "0");
        Console.Write("Enter second number: ");
        int second = int.Parse(Console.ReadLine() ?? "0");
        Console.Write("Enter third number: ");
        int third = int.Parse(Console.ReadLine() ?? "0");
        Console.WriteLine($"Largest = {Math.Max(first, Math.Max(second, third))}");
    }
}

