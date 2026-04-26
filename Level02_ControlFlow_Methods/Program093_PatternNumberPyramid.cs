/*
Program 093: Pattern Number Pyramid
Level: Level 02 - Control Flow & Methods
Folder: Level02_ControlFlow_Methods
File Name: Program093_PatternNumberPyramid.cs

Description: Prints a centered number pyramid pattern.

Sample Input:
4

Example Output:
   1
  121
 12321
1234321

Explanation: Nested loops print spaces, ascending numbers, and descending numbers for each row.
*/
using System;

class Program093_PatternNumberPyramid
{
    static void Main()
    {
        Console.Write("Enter rows: ");
        int rows = int.Parse(Console.ReadLine() ?? "0");

        for (int row = 1; row <= rows; row++)
        {
            for (int space = 1; space <= rows - row; space++)
                Console.Write(" ");

            for (int number = 1; number <= row; number++)
                Console.Write(number);

            for (int number = row - 1; number >= 1; number--)
                Console.Write(number);

            Console.WriteLine();
        }
    }
}

