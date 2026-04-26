/*
Program 152: Array Sum Average
Level: Level 04 - Data Structures & Algorithms
Folder: Level04_DataStructures_Algorithms
File Name: Program152_ArraySumAverage.cs

Description: Calculates the sum and average of array elements.

Sample Input:
4
5
10
15
20

Example Output:
Sum = 50
Average = 12.50

Explanation: A loop accumulates the total, then divides by the number of elements.
*/
using System;

class Program152_ArraySumAverage
{
    static void Main()
    {
        Console.Write("Enter array size: ");
        int size = int.Parse(Console.ReadLine() ?? "0");
        int[] numbers = new int[size];
        int sum = 0;

        for (int i = 0; i < size; i++)
        {
            Console.Write($"Element {i + 1}: ");
            numbers[i] = int.Parse(Console.ReadLine() ?? "0");
            sum += numbers[i];
        }

        Console.WriteLine($"Sum = {sum}");
        Console.WriteLine($"Average = {(size == 0 ? 0 : (double)sum / size):F2}");
    }
}

