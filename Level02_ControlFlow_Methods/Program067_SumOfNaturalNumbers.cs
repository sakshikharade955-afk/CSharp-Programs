/*
Program 067: Sum of Natural Numbers
Level: Level 02 - Control Flow & Methods
Folder: Level02_ControlFlow_Methods
File Name: Program067_SumOfNaturalNumbers.cs

Description: Calculates the sum of natural numbers from 1 to n.

Sample Input:
10

Example Output:
Sum = 55

Explanation: A loop adds each number to an accumulator variable.
*/
using System;

class Program067_SumOfNaturalNumbers
{
    static void Main()
    {
        Console.Write("Enter n: ");
        int n = int.Parse(Console.ReadLine() ?? "0");
        int sum = 0;

        for (int i = 1; i <= n; i++)
            sum += i;

        Console.WriteLine($"Sum = {sum}");
    }
}

