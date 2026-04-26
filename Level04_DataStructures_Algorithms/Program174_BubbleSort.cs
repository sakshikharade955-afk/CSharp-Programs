/*
Program 174: Bubble Sort
Level: Level 04 - Data Structures & Algorithms
Folder: Level04_DataStructures_Algorithms
File Name: Program174_BubbleSort.cs

Description: Sorts an array using bubble sort.

Sample Input:
5
5
1
4
2
8

Example Output:
Sorted: 1 2 4 5 8

Explanation: Bubble sort repeatedly swaps adjacent values that are in the wrong order.
*/
using System;

class Program174_BubbleSort
{
    static void Main()
    {
        Console.Write("Enter array size: ");
        int size = int.Parse(Console.ReadLine() ?? "0");
        int[] numbers = new int[size];
        for (int i = 0; i < size; i++)
            numbers[i] = int.Parse(Console.ReadLine() ?? "0");

        for (int pass = 0; pass < size - 1; pass++)
            for (int i = 0; i < size - pass - 1; i++)
                if (numbers[i] > numbers[i + 1])
                {
                    int temp = numbers[i];
                    numbers[i] = numbers[i + 1];
                    numbers[i + 1] = temp;
                }

        Console.Write("Sorted: ");
        foreach (int number in numbers)
            Console.Write($"{number} ");
        Console.WriteLine();
    }
}

