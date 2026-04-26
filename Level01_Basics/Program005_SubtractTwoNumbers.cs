/*
Program 005: Subtract Two Numbers
Level: Level 01 - Basics
Folder: Level01_Basics
File Name: Program005_SubtractTwoNumbers.cs

Description: Reads two integers and subtracts the second from the first.

Sample Input:
50
18

Example Output:
Difference = 32

Explanation: The subtraction operator returns the numeric difference between two values.
*/
using System;

class Program005_SubtractTwoNumbers
{
    static void Main()
    {
        Console.Write("Enter first number: ");
        int first = int.Parse(Console.ReadLine() ?? "0");
        Console.Write("Enter second number: ");
        int second = int.Parse(Console.ReadLine() ?? "0");
        Console.WriteLine($"Difference = {first - second}");
    }
}

