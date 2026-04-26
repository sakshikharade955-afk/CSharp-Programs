/*
Program 090: Recursive Factorial
Level: Level 02 - Control Flow & Methods
Folder: Level02_ControlFlow_Methods
File Name: Program090_RecursiveFactorial.cs

Description: Calculates factorial using recursion.

Sample Input:
5

Example Output:
Factorial = 120

Explanation: A recursive method solves a problem by calling itself with a smaller value.
*/
using System;

class Program090_RecursiveFactorial
{
    static long Factorial(int number)
    {
        if (number <= 1)
            return 1;

        return number * Factorial(number - 1);
    }

    static void Main()
    {
        Console.Write("Enter a non-negative integer: ");
        int number = int.Parse(Console.ReadLine() ?? "0");
        Console.WriteLine($"Factorial = {Factorial(number)}");
    }
}

