/*
Program 156: Second Largest Array
Level: Level 04 - Data Structures & Algorithms
Folder: Level04_DataStructures_Algorithms
File Name: Program156_SecondLargestArray.cs

Description: Finds the second largest distinct number in an array.

Sample Input:
6
12
45
7
45
30
18

Example Output:
Second Largest = 30

Explanation: Two trackers store the largest and second largest distinct values during one scan.
*/
using System;

class Program156_SecondLargestArray
{
    static void Main()
    {
        Console.Write("Enter array size: ");
        int size = int.Parse(Console.ReadLine() ?? "0");
        int largest = int.MinValue;
        int secondLargest = int.MinValue;

        for (int i = 0; i < size; i++)
        {
            int number = int.Parse(Console.ReadLine() ?? "0");
            if (number > largest)
            {
                secondLargest = largest;
                largest = number;
            }
            else if (number > secondLargest && number != largest)
            {
                secondLargest = number;
            }
        }

        Console.WriteLine(secondLargest == int.MinValue ? "No second largest distinct value." : $"Second Largest = {secondLargest}");
    }
}

