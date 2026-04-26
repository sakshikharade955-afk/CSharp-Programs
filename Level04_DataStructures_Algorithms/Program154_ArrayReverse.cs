/*
Program 154: Array Reverse
Level: Level 04 - Data Structures & Algorithms
Folder: Level04_DataStructures_Algorithms
File Name: Program154_ArrayReverse.cs

Description: Reverses an array without using Array.Reverse.

Sample Input:
5
1
2
3
4
5

Example Output:
Reversed: 5 4 3 2 1

Explanation: Two pointers swap elements from opposite ends until they meet.
*/
using System;

class Program154_ArrayReverse
{
    static void Main()
    {
        Console.Write("Enter array size: ");
        int size = int.Parse(Console.ReadLine() ?? "0");
        int[] numbers = new int[size];

        for (int i = 0; i < size; i++)
            numbers[i] = int.Parse(Console.ReadLine() ?? "0");

        int left = 0;
        int right = size - 1;
        while (left < right)
        {
            int temp = numbers[left];
            numbers[left] = numbers[right];
            numbers[right] = temp;
            left++;
            right--;
        }

        Console.Write("Reversed: ");
        foreach (int number in numbers)
            Console.Write($"{number} ");
        Console.WriteLine();
    }
}

