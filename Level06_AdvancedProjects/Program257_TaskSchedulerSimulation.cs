/*
Program 257: Task Scheduler Simulation
Level: Level 06 - Advanced Projects
Folder: Level06_AdvancedProjects
File Name: Program257_TaskSchedulerSimulation.cs

Description: Simulates scheduling and running named tasks.

Sample Input:
No input

Example Output:
Running Backup
Running Email Report

Explanation: A queue models scheduled work that is processed in first-in, first-out order.
*/
using System;
using System.Collections.Generic;

class Program257_TaskSchedulerSimulation
{
    static void Main()
    {
        Queue<string> tasks = new Queue<string>();
        tasks.Enqueue("Backup");
        tasks.Enqueue("Email Report");

        while (tasks.Count > 0)
            Console.WriteLine($"Running {tasks.Dequeue()}");
    }
}

