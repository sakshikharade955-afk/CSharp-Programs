/*
Program 162: Matrix Transpose
Level: Level 04 - Data Structures & Algorithms
Folder: Level04_DataStructures_Algorithms
File Name: Program162_MatrixTranspose.cs

Description: Finds the transpose of a 3x3 matrix.

Sample Input:
1 2 3 4 5 6 7 8 9

Example Output:
Transpose:
1 4 7
2 5 8
3 6 9

Explanation: The transpose swaps rows and columns.
*/
using System;

class Program162_MatrixTranspose
{
    static void Main()
    {
        int[,] matrix = new int[3, 3];

        Console.WriteLine("Enter 3x3 matrix:");
        for (int row = 0; row < 3; row++)
            for (int column = 0; column < 3; column++)
                matrix[row, column] = int.Parse(Console.ReadLine() ?? "0");

        Console.WriteLine("Transpose:");
        for (int row = 0; row < 3; row++)
        {
            for (int column = 0; column < 3; column++)
                Console.Write($"{matrix[column, row]} ");
            Console.WriteLine();
        }
    }
}

