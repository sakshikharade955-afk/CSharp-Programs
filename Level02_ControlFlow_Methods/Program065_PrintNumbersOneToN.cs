/*
Program 065: Print Numbers One to N
Level: Level 02 - Control Flow & Methods
Folder: Level02_ControlFlow_Methods
File Name: Program065_PrintNumbersOneToN.cs

Description: Prints all numbers from 1 to a user-provided limit.

Sample Input:
5

Example Output:
1 2 3 4 5

Explanation: A for loop repeats output while the counter stays within the limit.
*/
using System;

class Program065_PrintNumbersOneToN
{
    static void Main()
    {
        Console.Write("Enter limit: ");
        int limit = int.Parse(Console.ReadLine() ?? "0");

        for (int i = 1; i <= limit; i++)
            Console.Write($"{i} ");

        Console.WriteLine();
    }
}

