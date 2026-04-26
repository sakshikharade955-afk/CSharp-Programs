/*
Program 280: Background Worker Simulation
Level: Level 06 - Advanced Projects
Folder: Level06_AdvancedProjects
File Name: Program280_BackgroundWorkerSimulation.cs

Description: Runs a background task while the main thread continues.

Sample Input:
No input

Example Output:
Main thread active.
Background work complete.

Explanation: Task.Run performs work asynchronously and Wait keeps the app alive until it completes.
*/
using System;
using System.Threading;
using System.Threading.Tasks;

class Program280_BackgroundWorkerSimulation
{
    static void Main()
    {
        Task worker = Task.Run(() =>
        {
            Thread.Sleep(300);
            Console.WriteLine("Background work complete.");
        });

        Console.WriteLine("Main thread active.");
        worker.Wait();
    }
}

