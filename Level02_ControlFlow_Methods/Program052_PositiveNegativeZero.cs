/*
Program 052: Positive Negative Zero
Level: Level 02 - Control Flow & Methods
Folder: Level02_ControlFlow_Methods
File Name: Program052_PositiveNegativeZero.cs

Description: Determines whether a number is positive, negative, or zero.

Sample Input:
-8

Example Output:
The number is negative.

Explanation: An if-else-if chain handles three mutually exclusive numeric cases.
*/
using System;

class Program052_PositiveNegativeZero
{
    static void Main()
    {
        Console.Write("Enter a number: ");
        double number = double.Parse(Console.ReadLine() ?? "0");

        if (number > 0)
            Console.WriteLine("The number is positive.");
        else if (number < 0)
            Console.WriteLine("The number is negative.");
        else
            Console.WriteLine("The number is zero.");
    }
}

