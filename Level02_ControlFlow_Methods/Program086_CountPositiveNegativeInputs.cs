/*
Program 086: Count Positive Negative Inputs
Level: Level 02 - Control Flow & Methods
Folder: Level02_ControlFlow_Methods
File Name: Program086_CountPositiveNegativeInputs.cs

Description: Counts positive, negative, and zero values from a fixed number of inputs.

Sample Input:
5
4
-2
0
7
-9

Example Output:
Positive = 2
Negative = 2
Zero = 1

Explanation: Conditional branches update separate counters for each input category.
*/
using System;

class Program086_CountPositiveNegativeInputs
{
    static void Main()
    {
        Console.Write("How many numbers? ");
        int count = int.Parse(Console.ReadLine() ?? "0");
        int positive = 0;
        int negative = 0;
        int zero = 0;

        for (int i = 1; i <= count; i++)
        {
            Console.Write($"Enter number {i}: ");
            int number = int.Parse(Console.ReadLine() ?? "0");

            if (number > 0)
                positive++;
            else if (number < 0)
                negative++;
            else
                zero++;
        }

        Console.WriteLine($"Positive = {positive}");
        Console.WriteLine($"Negative = {negative}");
        Console.WriteLine($"Zero = {zero}");
    }
}

