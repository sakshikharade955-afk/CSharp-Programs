/*
Program 178: Quick Sort
Level: Level 04 - Data Structures & Algorithms
Folder: Level04_DataStructures_Algorithms
File Name: Program178_QuickSort.cs

Description: Sorts an array using quick sort.

Sample Input:
6
10
7
8
9
1
5

Example Output:
Sorted: 1 5 7 8 9 10

Explanation: Quick sort partitions around a pivot and recursively sorts both sides.
*/
using System;

class Program178_QuickSort
{
    static void QuickSort(int[] array, int low, int high)
    {
        if (low < high)
        {
            int pivotIndex = Partition(array, low, high);
            QuickSort(array, low, pivotIndex - 1);
            QuickSort(array, pivotIndex + 1, high);
        }
    }

    static int Partition(int[] array, int low, int high)
    {
        int pivot = array[high];
        int i = low - 1;

        for (int j = low; j < high; j++)
        {
            if (array[j] <= pivot)
            {
                i++;
                int temp = array[i];
                array[i] = array[j];
                array[j] = temp;
            }
        }

        int swap = array[i + 1];
        array[i + 1] = array[high];
        array[high] = swap;
        return i + 1;
    }

    static void Main()
    {
        Console.Write("Enter array size: ");
        int size = int.Parse(Console.ReadLine() ?? "0");
        int[] numbers = new int[size];
        for (int i = 0; i < size; i++)
            numbers[i] = int.Parse(Console.ReadLine() ?? "0");

        QuickSort(numbers, 0, size - 1);
        Console.Write("Sorted: ");
        foreach (int number in numbers)
            Console.Write($"{number} ");
        Console.WriteLine();
    }
}

