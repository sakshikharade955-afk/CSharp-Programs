/*
Program 158: Merge Two Arrays
Level: Level 04 - Data Structures & Algorithms
Folder: Level04_DataStructures_Algorithms
File Name: Program158_MergeTwoArrays.cs

Description: Merges two arrays into one combined array.

Sample Input:
3
1
2
3
2
4
5

Example Output:
Merged Array: 1 2 3 4 5

Explanation: Elements from both arrays are copied into one larger array.
*/
using System;

class Program158_MergeTwoArrays
{
    static void Main()
    {
        Console.Write("Enter first array size: ");
        int firstSize = int.Parse(Console.ReadLine() ?? "0");
        int[] first = new int[firstSize];
        for (int i = 0; i < firstSize; i++)
            first[i] = int.Parse(Console.ReadLine() ?? "0");

        Console.Write("Enter second array size: ");
        int secondSize = int.Parse(Console.ReadLine() ?? "0");
        int[] second = new int[secondSize];
        for (int i = 0; i < secondSize; i++)
            second[i] = int.Parse(Console.ReadLine() ?? "0");

        int[] merged = new int[firstSize + secondSize];
        for (int i = 0; i < firstSize; i++)
            merged[i] = first[i];
        for (int i = 0; i < secondSize; i++)
            merged[firstSize + i] = second[i];

        Console.Write("Merged Array: ");
        foreach (int number in merged)
            Console.Write($"{number} ");
        Console.WriteLine();
    }
}

