/*
Program 161: Matrix Multiplication
Level: Level 04 - Data Structures & Algorithms
Folder: Level04_DataStructures_Algorithms
File Name: Program161_MatrixMultiplication.cs

Description: Multiplies two 2x2 matrices.

Sample Input:
1 2 3 4
5 6 7 8

Example Output:
Product Matrix:
19 22
43 50

Explanation: Each result cell is the sum of row values multiplied by matching column values.
*/
using System;

class Program161_MatrixMultiplication
{
    static void Main()
    {
        int[,] first = new int[2, 2];
        int[,] second = new int[2, 2];
        int[,] product = new int[2, 2];

        Console.WriteLine("Enter first 2x2 matrix:");
        for (int row = 0; row < 2; row++)
            for (int column = 0; column < 2; column++)
                first[row, column] = int.Parse(Console.ReadLine() ?? "0");

        Console.WriteLine("Enter second 2x2 matrix:");
        for (int row = 0; row < 2; row++)
            for (int column = 0; column < 2; column++)
                second[row, column] = int.Parse(Console.ReadLine() ?? "0");

        for (int row = 0; row < 2; row++)
            for (int column = 0; column < 2; column++)
                for (int k = 0; k < 2; k++)
                    product[row, column] += first[row, k] * second[k, column];

        Console.WriteLine("Product Matrix:");
        for (int row = 0; row < 2; row++)
        {
            for (int column = 0; column < 2; column++)
                Console.Write($"{product[row, column]} ");
            Console.WriteLine();
        }
    }
}

