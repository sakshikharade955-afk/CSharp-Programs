/*
Program 237: Async Delay Demo
Level: Level 05 - File Handling, LINQ & Async
Folder: Level05_FileHandling_LINQ_Async
File Name: Program237_AsyncDelayDemo.cs

Description: Demonstrates an asynchronous delay.

Sample Input:
No input

Example Output:
Starting task...
Task completed.

Explanation: await pauses the async method without blocking the underlying thread.
*/
using System;
using System.Threading.Tasks;

class Program237_AsyncDelayDemo
{
    static async Task Main()
    {
        Console.WriteLine("Starting task...");
        await Task.Delay(500);
        Console.WriteLine("Task completed.");
    }
}

