/*
Program 216: CSV Read Students Average
Level: Level 05 - File Handling, LINQ & Async
Folder: Level05_FileHandling_LINQ_Async
File Name: Program216_CsvReadStudentsAverage.cs

Description: Reads student marks from a CSV file and calculates the average.

Sample Input:
No input

Example Output:
Average Marks = 85.67

Explanation: The header row is skipped, then each line is split into fields.
*/
using System;
using System.IO;
using System.Linq;

class Program216_CsvReadStudentsAverage
{
    static void Main()
    {
        File.WriteAllLines("studentmarks.csv", new[] { "Name,Marks", "Asha,88", "Dev,76", "Meera,93" });
        double average = File.ReadLines("studentmarks.csv")
            .Skip(1)
            .Select(line => int.Parse(line.Split(',')[1]))
            .Average();

        Console.WriteLine($"Average Marks = {average:F2}");
    }
}

