/*
Program 010: Swap Using Temporary Variable
Level: Level 01 - Basics
Folder: Level01_Basics
File Name: Program010_SwapUsingTemporaryVariable.cs

Description: Swaps the values of two variables using a temporary variable.

Sample Input:
5
9

Example Output:
Before Swap: a = 5, b = 9
After Swap: a = 9, b = 5

Explanation: A temporary variable safely stores one value while the swap happens.
*/
using System;

class Program010_SwapUsingTemporaryVariable
{
    static void Main()
    {
        Console.Write("Enter value for a: ");
        int a = int.Parse(Console.ReadLine() ?? "0");
        Console.Write("Enter value for b: ");
        int b = int.Parse(Console.ReadLine() ?? "0");

        Console.WriteLine($"Before Swap: a = {a}, b = {b}");
        int temp = a;
        a = b;
        b = temp;
        Console.WriteLine($"After Swap: a = {a}, b = {b}");
    }
}

