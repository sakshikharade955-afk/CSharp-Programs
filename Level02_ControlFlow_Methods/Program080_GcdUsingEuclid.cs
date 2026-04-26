/*
Program 080: GCD Using Euclid
Level: Level 02 - Control Flow & Methods
Folder: Level02_ControlFlow_Methods
File Name: Program080_GcdUsingEuclid.cs

Description: Calculates the greatest common divisor of two integers.

Sample Input:
48
18

Example Output:
GCD = 6

Explanation: Euclid's algorithm repeatedly replaces the larger problem with a remainder.
*/
using System;

class Program080_GcdUsingEuclid
{
    static void Main()
    {
        Console.Write("Enter first number: ");
        int a = Math.Abs(int.Parse(Console.ReadLine() ?? "0"));
        Console.Write("Enter second number: ");
        int b = Math.Abs(int.Parse(Console.ReadLine() ?? "0"));

        while (b != 0)
        {
            int remainder = a % b;
            a = b;
            b = remainder;
        }

        Console.WriteLine($"GCD = {a}");
    }
}

