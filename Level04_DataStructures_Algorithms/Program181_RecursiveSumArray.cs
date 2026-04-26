/*
Program 181: Recursive Sum Array
Level: Level 04 - Data Structures & Algorithms
Folder: Level04_DataStructures_Algorithms
File Name: Program181_RecursiveSumArray.cs

Description: Calculates array sum using recursion.

Sample Input:
4
3
6
9
12

Example Output:
Sum = 30

Explanation: The recursive method adds the current element to the sum of the remaining elements.
*/
using System;

class Program181_RecursiveSumArray
{
    static int Sum(int[] numbers, int index)
    {
        if (index == numbers.Length)
            return 0;

        return numbers[index] + Sum(numbers, index + 1);
    }

    static void Main()
    {
        Console.Write("Enter array size: ");
        int size = int.Parse(Console.ReadLine() ?? "0");
        int[] numbers = new int[size];
        for (int i = 0; i < size; i++)
            numbers[i] = int.Parse(Console.ReadLine() ?? "0");

        Console.WriteLine($"Sum = {Sum(numbers, 0)}");
    }
}

