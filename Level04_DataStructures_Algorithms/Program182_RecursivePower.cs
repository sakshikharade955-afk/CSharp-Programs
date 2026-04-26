/*
Program 182: Recursive Power
Level: Level 04 - Data Structures & Algorithms
Folder: Level04_DataStructures_Algorithms
File Name: Program182_RecursivePower.cs

Description: Calculates a number raised to a non-negative exponent using recursion.

Sample Input:
2
5

Example Output:
Result = 32

Explanation: The recursive method multiplies the base value until the exponent reaches zero.
*/
using System;

class Program182_RecursivePower
{
    static long Power(int baseValue, int exponent)
    {
        if (exponent == 0)
            return 1;

        return baseValue * Power(baseValue, exponent - 1);
    }

    static void Main()
    {
        Console.Write("Enter base value: ");
        int baseValue = int.Parse(Console.ReadLine() ?? "0");
        Console.Write("Enter exponent: ");
        int exponent = int.Parse(Console.ReadLine() ?? "0");
        Console.WriteLine($"Result = {Power(baseValue, exponent)}");
    }
}

