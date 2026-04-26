/*
Program 092: Pattern Right Triangle
Level: Level 02 - Control Flow & Methods
Folder: Level02_ControlFlow_Methods
File Name: Program092_PatternRightTriangle.cs

Description: Prints a right triangle star pattern.

Sample Input:
4

Example Output:
*
**
***
****

Explanation: Nested loops control rows and the number of stars printed per row.
*/
using System;

class Program092_PatternRightTriangle
{
    static void Main()
    {
        Console.Write("Enter rows: ");
        int rows = int.Parse(Console.ReadLine() ?? "0");

        for (int row = 1; row <= rows; row++)
        {
            for (int column = 1; column <= row; column++)
                Console.Write("*");

            Console.WriteLine();
        }
    }
}

