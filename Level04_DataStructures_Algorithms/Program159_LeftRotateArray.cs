/*
Program 159: Left Rotate Array
Level: Level 04 - Data Structures & Algorithms
Folder: Level04_DataStructures_Algorithms
File Name: Program159_LeftRotateArray.cs

Description: Left-rotates an array by a given number of positions.

Sample Input:
5
1
2
3
4
5
2

Example Output:
Rotated Array: 3 4 5 1 2

Explanation: Each element moves to a new index based on the rotation count.
*/
using System;

class Program159_LeftRotateArray
{
    static void Main()
    {
        Console.Write("Enter array size: ");
        int size = int.Parse(Console.ReadLine() ?? "0");
        int[] numbers = new int[size];
        for (int i = 0; i < size; i++)
            numbers[i] = int.Parse(Console.ReadLine() ?? "0");

        Console.Write("Enter rotation count: ");
        int rotations = int.Parse(Console.ReadLine() ?? "0") % size;
        int[] rotated = new int[size];

        for (int i = 0; i < size; i++)
            rotated[i] = numbers[(i + rotations) % size];

        Console.Write("Rotated Array: ");
        foreach (int number in rotated)
            Console.Write($"{number} ");
        Console.WriteLine();
    }
}

