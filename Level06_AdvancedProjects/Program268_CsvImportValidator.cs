/*
Program 268: CSV Import Validator
Level: Level 06 - Advanced Projects
Folder: Level06_AdvancedProjects
File Name: Program268_CsvImportValidator.cs

Description: Validates CSV rows and reports invalid records.

Sample Input:
No input

Example Output:
Valid Rows = 2
Invalid Rows = 1

Explanation: Each row is split into fields and checked for required values.
*/
using System;
using System.IO;
using System.Linq;

class Program268_CsvImportValidator
{
    static void Main()
    {
        File.WriteAllLines("import.csv", new[] { "Name,Email", "Asha,asha@example.com", "Dev,", "Meera,meera@example.com" });
        var rows = File.ReadLines("import.csv").Skip(1).Select(line => line.Split(',')).ToList();
        int valid = rows.Count(parts => parts.Length == 2 && parts[0] != string.Empty && parts[1].Contains("@"));
        Console.WriteLine($"Valid Rows = {valid}");
        Console.WriteLine($"Invalid Rows = {rows.Count - valid}");
    }
}

