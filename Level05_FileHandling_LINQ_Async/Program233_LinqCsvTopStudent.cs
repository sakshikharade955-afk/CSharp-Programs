/*
Program 233: LINQ CSV Top Student
Level: Level 05 - File Handling, LINQ & Async
Folder: Level05_FileHandling_LINQ_Async
File Name: Program233_LinqCsvTopStudent.cs

Description: Finds the top-scoring student from a CSV file.

Sample Input:
No input

Example Output:
Top Student = Meera (94)

Explanation: CSV records are projected into objects, sorted, and the first result is selected.
*/
using System;
using System.IO;
using System.Linq;

class Program233_LinqCsvTopStudent
{
    static void Main()
    {
        File.WriteAllLines("tops.csv", new[] { "Name,Marks", "Asha,88", "Dev,79", "Meera,94" });
        var topStudent = File.ReadLines("tops.csv")
            .Skip(1)
            .Select(line => line.Split(','))
            .Select(parts => new { Name = parts[0], Marks = int.Parse(parts[1]) })
            .OrderByDescending(student => student.Marks)
            .First();

        Console.WriteLine($"Top Student = {topStudent.Name} ({topStudent.Marks})");
    }
}

