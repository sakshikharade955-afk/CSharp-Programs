/*
Program 085: Running Total Until Zero
Level: Level 02 - Control Flow & Methods
Folder: Level02_ControlFlow_Methods
File Name: Program085_RunningTotalUntilZero.cs

Description: Keeps accepting numbers and adding them until the user enters zero.

Sample Input:
5
12
-2
0

Example Output:
Total = 15

Explanation: A sentinel value, zero, signals the loop to stop reading input.
*/
using System;

class Program085_RunningTotalUntilZero
{
    static void Main()
    {
        int total = 0;
        int number;

        do
        {
            Console.Write("Enter a number (0 to stop): ");
            number = int.Parse(Console.ReadLine() ?? "0");
            total += number;
        } while (number != 0);

        Console.WriteLine($"Total = {total}");
    }
}

