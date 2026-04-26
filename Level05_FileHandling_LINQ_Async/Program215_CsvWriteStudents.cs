/*
Program 215: CSV Write Students
Level: Level 05 - File Handling, LINQ & Async
Folder: Level05_FileHandling_LINQ_Async
File Name: Program215_CsvWriteStudents.cs

Description: Writes simple student records to a CSV file.

Sample Input:
No input

Example Output:
students.csv created with 3 records.

Explanation: CSV files store rows as text with comma-separated fields.
*/
using System;
using System.IO;

class Program215_CsvWriteStudents
{
    static void Main()
    {
        string[] lines =
        {
            "Name,Marks",
            "Asha,88",
            "Dev,76",
            "Meera,93"
        };

        File.WriteAllLines("students.csv", lines);
        Console.WriteLine("students.csv created with 3 records.");
    }
}

