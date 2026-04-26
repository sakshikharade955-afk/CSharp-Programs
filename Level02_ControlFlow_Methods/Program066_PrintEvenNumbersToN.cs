/*
Program 066: Print Even Numbers to N
Level: Level 02 - Control Flow & Methods
Folder: Level02_ControlFlow_Methods
File Name: Program066_PrintEvenNumbersToN.cs

Description: Prints all even numbers from 2 to a user-provided limit.

Sample Input:
10

Example Output:
2 4 6 8 10

Explanation: The loop counter increases by 2 to visit only even values.
*/
using System;

class Program066_PrintEvenNumbersToN
{
    static void Main()
    {
        Console.Write("Enter limit: ");
        int limit = int.Parse(Console.ReadLine() ?? "0");

        for (int i = 2; i <= limit; i += 2)
            Console.Write($"{i} ");

        Console.WriteLine();
    }
}

