/*
Program 155: Count Even Odd in Array
Level: Level 04 - Data Structures & Algorithms
Folder: Level04_DataStructures_Algorithms
File Name: Program155_CountEvenOddInArray.cs

Description: Counts even and odd numbers in an array.

Sample Input:
6
2
7
8
11
14
19

Example Output:
Even Count = 3
Odd Count = 3

Explanation: Each value is checked with the modulus operator and counted by category.
*/
using System;

class Program155_CountEvenOddInArray
{
    static void Main()
    {
        Console.Write("Enter array size: ");
        int size = int.Parse(Console.ReadLine() ?? "0");
        int even = 0;
        int odd = 0;

        for (int i = 0; i < size; i++)
        {
            int number = int.Parse(Console.ReadLine() ?? "0");
            if (number % 2 == 0)
                even++;
            else
                odd++;
        }

        Console.WriteLine($"Even Count = {even}");
        Console.WriteLine($"Odd Count = {odd}");
    }
}

