/*
Program 177: Merge Sort
Level: Level 04 - Data Structures & Algorithms
Folder: Level04_DataStructures_Algorithms
File Name: Program177_MergeSort.cs

Description: Sorts an array using merge sort.

Sample Input:
6
38
27
43
3
9
82

Example Output:
Sorted: 3 9 27 38 43 82

Explanation: Merge sort divides the array into halves, sorts them, and merges the sorted halves.
*/
using System;

class Program177_MergeSort
{
    static void MergeSort(int[] array, int left, int right)
    {
        if (left >= right)
            return;

        int middle = left + (right - left) / 2;
        MergeSort(array, left, middle);
        MergeSort(array, middle + 1, right);
        Merge(array, left, middle, right);
    }

    static void Merge(int[] array, int left, int middle, int right)
    {
        int[] temp = new int[right - left + 1];
        int i = left;
        int j = middle + 1;
        int k = 0;

        while (i <= middle && j <= right)
            temp[k++] = array[i] <= array[j] ? array[i++] : array[j++];
        while (i <= middle)
            temp[k++] = array[i++];
        while (j <= right)
            temp[k++] = array[j++];

        for (int index = 0; index < temp.Length; index++)
            array[left + index] = temp[index];
    }

    static void Main()
    {
        Console.Write("Enter array size: ");
        int size = int.Parse(Console.ReadLine() ?? "0");
        int[] numbers = new int[size];
        for (int i = 0; i < size; i++)
            numbers[i] = int.Parse(Console.ReadLine() ?? "0");

        MergeSort(numbers, 0, size - 1);
        Console.Write("Sorted: ");
        foreach (int number in numbers)
            Console.Write($"{number} ");
        Console.WriteLine();
    }
}

