/*
Program 192: Move Zeros to End
Level: Level 04 - Data Structures & Algorithms
Folder: Level04_DataStructures_Algorithms
File Name: Program192_MoveZerosToEnd.cs

Description: Moves all zero values to the end of an array while preserving non-zero order.

Sample Input:
6
0
1
0
3
12
0

Example Output:
Result: 1 3 12 0 0 0

Explanation: A write index places non-zero values first, then fills remaining positions with zeros.
*/
using System;

class Program192_MoveZerosToEnd
{
    static void Main()
    {
        Console.Write("Enter array size: ");
        int size = int.Parse(Console.ReadLine() ?? "0");
        int[] numbers = new int[size];
        for (int i = 0; i < size; i++)
            numbers[i] = int.Parse(Console.ReadLine() ?? "0");

        int writeIndex = 0;
        for (int i = 0; i < size; i++)
            if (numbers[i] != 0)
                numbers[writeIndex++] = numbers[i];

        while (writeIndex < size)
            numbers[writeIndex++] = 0;

        Console.Write("Result: ");
        foreach (int number in numbers)
            Console.Write($"{number} ");
        Console.WriteLine();
    }
}

