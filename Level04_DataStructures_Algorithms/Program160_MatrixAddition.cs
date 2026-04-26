/*
Program 160: Matrix Addition
Level: Level 04 - Data Structures & Algorithms
Folder: Level04_DataStructures_Algorithms
File Name: Program160_MatrixAddition.cs

Description: Adds two 2x2 matrices.

Sample Input:
1 2 3 4
5 6 7 8

Example Output:
Sum Matrix:
6 8
10 12

Explanation: Matrix addition adds values at matching row and column positions.
*/
using System;

class Program160_MatrixAddition
{
    static void Main()
    {
        int[,] first = new int[2, 2];
        int[,] second = new int[2, 2];

        Console.WriteLine("Enter first 2x2 matrix:");
        for (int row = 0; row < 2; row++)
            for (int column = 0; column < 2; column++)
                first[row, column] = int.Parse(Console.ReadLine() ?? "0");

        Console.WriteLine("Enter second 2x2 matrix:");
        for (int row = 0; row < 2; row++)
            for (int column = 0; column < 2; column++)
                second[row, column] = int.Parse(Console.ReadLine() ?? "0");

        Console.WriteLine("Sum Matrix:");
        for (int row = 0; row < 2; row++)
        {
            for (int column = 0; column < 2; column++)
                Console.Write($"{first[row, column] + second[row, column]} ");
            Console.WriteLine();
        }
    }
}

