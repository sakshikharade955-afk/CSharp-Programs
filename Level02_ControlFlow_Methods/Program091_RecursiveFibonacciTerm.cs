/*
Program 091: Recursive Fibonacci Term
Level: Level 02 - Control Flow & Methods
Folder: Level02_ControlFlow_Methods
File Name: Program091_RecursiveFibonacciTerm.cs

Description: Finds a Fibonacci term using recursion.

Sample Input:
6

Example Output:
Fibonacci Term = 8

Explanation: The recursive method returns n when n is 0 or 1, otherwise it adds the two previous terms.
*/
using System;

class Program091_RecursiveFibonacciTerm
{
    static int Fibonacci(int term)
    {
        if (term <= 1)
            return term;

        return Fibonacci(term - 1) + Fibonacci(term - 2);
    }

    static void Main()
    {
        Console.Write("Enter term number: ");
        int term = int.Parse(Console.ReadLine() ?? "0");
        Console.WriteLine($"Fibonacci Term = {Fibonacci(term)}");
    }
}

