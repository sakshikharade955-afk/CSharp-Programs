/*
Program 077: Fibonacci Series
Level: Level 02 - Control Flow & Methods
Folder: Level02_ControlFlow_Methods
File Name: Program077_FibonacciSeries.cs

Description: Prints the first n terms of the Fibonacci sequence.

Sample Input:
7

Example Output:
0 1 1 2 3 5 8

Explanation: Each term after the first two is the sum of the previous two terms.
*/
using System;

class Program077_FibonacciSeries
{
    static void Main()
    {
        Console.Write("Enter number of terms: ");
        int terms = int.Parse(Console.ReadLine() ?? "0");
        int first = 0;
        int second = 1;

        for (int i = 0; i < terms; i++)
        {
            Console.Write($"{first} ");
            int next = first + second;
            first = second;
            second = next;
        }

        Console.WriteLine();
    }
}

