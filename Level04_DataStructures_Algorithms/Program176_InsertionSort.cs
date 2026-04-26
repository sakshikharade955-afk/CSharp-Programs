/*
Program 176: Insertion Sort
Level: Level 04 - Data Structures & Algorithms
Folder: Level04_DataStructures_Algorithms
File Name: Program176_InsertionSort.cs

Description: Sorts an array using insertion sort.

Sample Input:
5
9
5
1
4
3

Example Output:
Sorted: 1 3 4 5 9

Explanation: Insertion sort builds a sorted section by inserting each value into its correct position.
*/
using System;

class Program176_InsertionSort
{
    static void Main()
    {
        Console.Write("Enter array size: ");
        int size = int.Parse(Console.ReadLine() ?? "0");
        int[] numbers = new int[size];
        for (int i = 0; i < size; i++)
            numbers[i] = int.Parse(Console.ReadLine() ?? "0");

        for (int i = 1; i < size; i++)
        {
            int key = numbers[i];
            int j = i - 1;

            while (j >= 0 && numbers[j] > key)
            {
                numbers[j + 1] = numbers[j];
                j--;
            }

            numbers[j + 1] = key;
        }

        Console.Write("Sorted: ");
        foreach (int number in numbers)
            Console.Write($"{number} ");
        Console.WriteLine();
    }
}

