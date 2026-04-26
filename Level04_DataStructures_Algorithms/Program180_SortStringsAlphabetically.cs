/*
Program 180: Sort Strings Alphabetically
Level: Level 04 - Data Structures & Algorithms
Folder: Level04_DataStructures_Algorithms
File Name: Program180_SortStringsAlphabetically.cs

Description: Sorts a list of names alphabetically.

Sample Input:
4
Ravi
Asha
Meera
Dev

Example Output:
Sorted Names: Asha Dev Meera Ravi

Explanation: String comparison sorts words based on alphabetical order.
*/
using System;

class Program180_SortStringsAlphabetically
{
    static void Main()
    {
        Console.Write("Enter number of names: ");
        int count = int.Parse(Console.ReadLine() ?? "0");
        string[] names = new string[count];

        for (int i = 0; i < count; i++)
            names[i] = Console.ReadLine() ?? string.Empty;

        Array.Sort(names, StringComparer.OrdinalIgnoreCase);
        Console.Write("Sorted Names: ");
        foreach (string name in names)
            Console.Write($"{name} ");
        Console.WriteLine();
    }
}

