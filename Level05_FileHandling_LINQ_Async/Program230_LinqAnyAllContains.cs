/*
Program 230: LINQ Any All Contains
Level: Level 05 - File Handling, LINQ & Async
Folder: Level05_FileHandling_LINQ_Async
File Name: Program230_LinqAnyAllContains.cs

Description: Demonstrates Any, All, and Contains LINQ checks.

Sample Input:
No input

Example Output:
Any Failed: True
All Passed: False
Contains 90: True

Explanation: These methods answer common yes-or-no collection questions.
*/
using System;
using System.Linq;

class Program230_LinqAnyAllContains
{
    static void Main()
    {
        int[] marks = { 90, 65, 42, 78 };
        Console.WriteLine($"Any Failed: {marks.Any(mark => mark < 50)}");
        Console.WriteLine($"All Passed: {marks.All(mark => mark >= 50)}");
        Console.WriteLine($"Contains 90: {marks.Contains(90)}");
    }
}

