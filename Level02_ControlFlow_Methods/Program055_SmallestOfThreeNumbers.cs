/*
Program 055: Smallest of Three Numbers
Level: Level 02 - Control Flow & Methods
Folder: Level02_ControlFlow_Methods
File Name: Program055_SmallestOfThreeNumbers.cs

Description: Finds the smallest among three integers.

Sample Input:
12
5
28

Example Output:
Smallest = 5

Explanation: Nested Math.Min calls compare the values and return the minimum.
*/
using System;

class Program055_SmallestOfThreeNumbers
{
    static void Main()
    {
        Console.Write("Enter first number: ");
        int first = int.Parse(Console.ReadLine() ?? "0");
        Console.Write("Enter second number: ");
        int second = int.Parse(Console.ReadLine() ?? "0");
        Console.Write("Enter third number: ");
        int third = int.Parse(Console.ReadLine() ?? "0");
        Console.WriteLine($"Smallest = {Math.Min(first, Math.Min(second, third))}");
    }
}

