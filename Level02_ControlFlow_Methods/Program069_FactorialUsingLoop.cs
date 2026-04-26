/*
Program 069: Factorial Using Loop
Level: Level 02 - Control Flow & Methods
Folder: Level02_ControlFlow_Methods
File Name: Program069_FactorialUsingLoop.cs

Description: Calculates the factorial of a non-negative integer.

Sample Input:
5

Example Output:
Factorial = 120

Explanation: Factorial multiplies all whole numbers from 1 to the given number.
*/
using System;

class Program069_FactorialUsingLoop
{
    static void Main()
    {
        Console.Write("Enter a non-negative integer: ");
        int number = int.Parse(Console.ReadLine() ?? "0");
        long factorial = 1;

        for (int i = 2; i <= number; i++)
            factorial *= i;

        Console.WriteLine($"Factorial = {factorial}");
    }
}

