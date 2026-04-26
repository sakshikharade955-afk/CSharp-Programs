/*
Program 081: LCM Calculator
Level: Level 02 - Control Flow & Methods
Folder: Level02_ControlFlow_Methods
File Name: Program081_LcmCalculator.cs

Description: Calculates the least common multiple of two integers.

Sample Input:
12
18

Example Output:
LCM = 36

Explanation: The LCM can be calculated from the product of two numbers divided by their GCD.
*/
using System;

class Program081_LcmCalculator
{
    static int Gcd(int a, int b)
    {
        while (b != 0)
        {
            int remainder = a % b;
            a = b;
            b = remainder;
        }

        return Math.Abs(a);
    }

    static void Main()
    {
        Console.Write("Enter first number: ");
        int first = int.Parse(Console.ReadLine() ?? "0");
        Console.Write("Enter second number: ");
        int second = int.Parse(Console.ReadLine() ?? "0");
        int lcm = Math.Abs(first * second) / Gcd(first, second);
        Console.WriteLine($"LCM = {lcm}");
    }
}

