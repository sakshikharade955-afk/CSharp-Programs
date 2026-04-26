/*
Program 225: LINQ Student Objects
Level: Level 05 - File Handling, LINQ & Async
Folder: Level05_FileHandling_LINQ_Async
File Name: Program225_LinqStudentObjects.cs

Description: Filters student objects by marks using LINQ.

Sample Input:
No input

Example Output:
High Scorers:
Asha
Meera

Explanation: LINQ works on object collections and can filter by object properties.
*/
using System;
using System.Collections.Generic;
using System.Linq;

class Student225
{
    public string Name { get; set; } = string.Empty;
    public int Marks { get; set; }
}

class Program225_LinqStudentObjects
{
    static void Main()
    {
        List<Student225> students = new List<Student225>
        {
            new Student225 { Name = "Asha", Marks = 91 },
            new Student225 { Name = "Dev", Marks = 72 },
            new Student225 { Name = "Meera", Marks = 88 }
        };

        var highScorers = students.Where(student => student.Marks >= 85);
        Console.WriteLine("High Scorers:");
        foreach (Student225 student in highScorers)
            Console.WriteLine(student.Name);
    }
}

