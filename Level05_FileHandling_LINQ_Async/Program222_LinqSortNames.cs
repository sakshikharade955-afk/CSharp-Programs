/*
Program 222: LINQ Sort Names
Level: Level 05 - File Handling, LINQ & Async
Folder: Level05_FileHandling_LINQ_Async
File Name: Program222_LinqSortNames.cs

Description: Sorts names alphabetically using LINQ.

Sample Input:
No input

Example Output:
Asha Dev Meera Ravi

Explanation: OrderBy returns a sorted sequence without changing the original array.
*/
using System;
using System.Linq;

class Program222_LinqSortNames
{
    static void Main()
    {
        string[] names = { "Ravi", "Asha", "Meera", "Dev" };
        var sortedNames = names.OrderBy(name => name);

        foreach (string name in sortedNames)
            Console.Write($"{name} ");
        Console.WriteLine();
    }
}

