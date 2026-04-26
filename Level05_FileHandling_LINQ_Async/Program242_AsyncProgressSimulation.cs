/*
Program 242: Async Progress Simulation
Level: Level 05 - File Handling, LINQ & Async
Folder: Level05_FileHandling_LINQ_Async
File Name: Program242_AsyncProgressSimulation.cs

Description: Simulates asynchronous progress updates.

Sample Input:
No input

Example Output:
Progress: 25%
Progress: 50%
Progress: 75%
Progress: 100%

Explanation: Repeated awaits model a long-running operation that reports progress.
*/
using System;
using System.Threading.Tasks;

class Program242_AsyncProgressSimulation
{
    static async Task Main()
    {
        for (int progress = 25; progress <= 100; progress += 25)
        {
            await Task.Delay(150);
            Console.WriteLine($"Progress: {progress}%");
        }
    }
}

