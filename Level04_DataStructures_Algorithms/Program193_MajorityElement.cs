/*
Program 193: Majority Element
Level: Level 04 - Data Structures & Algorithms
Folder: Level04_DataStructures_Algorithms
File Name: Program193_MajorityElement.cs

Description: Finds the element that appears more than half the time using Boyer-Moore voting.

Sample Input:
7
2
2
1
1
2
2
2

Example Output:
Majority Element = 2

Explanation: The voting algorithm cancels different values and keeps a likely majority candidate.
*/
using System;

class Program193_MajorityElement
{
    static void Main()
    {
        Console.Write("Enter array size: ");
        int size = int.Parse(Console.ReadLine() ?? "0");
        int candidate = 0;
        int votes = 0;

        for (int i = 0; i < size; i++)
        {
            int number = int.Parse(Console.ReadLine() ?? "0");
            if (votes == 0)
                candidate = number;

            votes += number == candidate ? 1 : -1;
        }

        Console.WriteLine($"Majority Element = {candidate}");
    }
}

