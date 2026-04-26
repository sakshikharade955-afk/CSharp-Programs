/*
Program 151: Array Input Display
Level: Level 04 - Data Structures & Algorithms
Folder: Level04_DataStructures_Algorithms
File Name: Program151_ArrayInputDisplay.cs

Description: Reads integers into an array and displays them.

Sample Input:
5
10 20 30 40 50

Example Output:
Array Elements: 10 20 30 40 50

Explanation: An array stores multiple values of the same type in indexed positions.
*/
using System;

class Program151_ArrayInputDisplay
{
    static void Main()
    {
        Console.Write("Enter array size: ");
        int size = int.Parse(Console.ReadLine() ?? "0");
        int[] numbers = new int[size];

        for (int i = 0; i < size; i++)
        {
            Console.Write($"Element {i + 1}: ");
            numbers[i] = int.Parse(Console.ReadLine() ?? "0");
        }

        Console.Write("Array Elements: ");
        foreach (int number in numbers)
            Console.Write($"{number} ");
        Console.WriteLine();
    }
}

