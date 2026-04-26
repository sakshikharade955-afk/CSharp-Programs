/*
Program 236: Task Run Demo
Level: Level 05 - File Handling, LINQ & Async
Folder: Level05_FileHandling_LINQ_Async
File Name: Program236_TaskRunDemo.cs

Description: Runs a calculation on a background task.

Sample Input:
No input

Example Output:
Task Result = 500500

Explanation: Task.Run schedules work and Result waits for the calculation to finish.
*/
using System;
using System.Linq;
using System.Threading.Tasks;

class Program236_TaskRunDemo
{
    static void Main()
    {
        Task<int> task = Task.Run(() => Enumerable.Range(1, 1000).Sum());
        Console.WriteLine($"Task Result = {task.Result}");
    }
}

