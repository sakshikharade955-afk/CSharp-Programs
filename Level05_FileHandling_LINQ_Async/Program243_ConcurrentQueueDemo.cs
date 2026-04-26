/*
Program 243: Concurrent Queue Demo
Level: Level 05 - File Handling, LINQ & Async
Folder: Level05_FileHandling_LINQ_Async
File Name: Program243_ConcurrentQueueDemo.cs

Description: Demonstrates adding and removing items with ConcurrentQueue.

Sample Input:
No input

Example Output:
Processed: Job-1
Processed: Job-2

Explanation: ConcurrentQueue is designed for thread-safe first-in, first-out access.
*/
using System;
using System.Collections.Concurrent;

class Program243_ConcurrentQueueDemo
{
    static void Main()
    {
        ConcurrentQueue<string> jobs = new ConcurrentQueue<string>();
        jobs.Enqueue("Job-1");
        jobs.Enqueue("Job-2");

        while (jobs.TryDequeue(out string? job))
            Console.WriteLine($"Processed: {job}");
    }
}

