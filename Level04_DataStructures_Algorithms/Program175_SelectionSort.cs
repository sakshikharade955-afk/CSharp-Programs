/*
Program 175: Selection Sort
Level: Level 04 - Data Structures & Algorithms
Folder: Level04_DataStructures_Algorithms
File Name: Program175_SelectionSort.cs

Description: Sorts an array using selection sort.

Sample Input:
5
64
25
12
22
11

Example Output:
Sorted: 11 12 22 25 64

Explanation: Selection sort repeatedly selects the smallest remaining value and moves it forward.
*/
using System;

class Program175_SelectionSort
{
    static void Main()
    {
        Console.Write("Enter array size: ");
        int size = int.Parse(Console.ReadLine() ?? "0");
        int[] numbers = new int[size];
        for (int i = 0; i < size; i++)
            numbers[i] = int.Parse(Console.ReadLine() ?? "0");

        for (int i = 0; i < size - 1; i++)
        {
            int minIndex = i;
            for (int j = i + 1; j < size; j++)
                if (numbers[j] < numbers[minIndex])
                    minIndex = j;

            int temp = numbers[i];
            numbers[i] = numbers[minIndex];
            numbers[minIndex] = temp;
        }

        Console.Write("Sorted: ");
        foreach (int number in numbers)
            Console.Write($"{number} ");
        Console.WriteLine();
    }
}

