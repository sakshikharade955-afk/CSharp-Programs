/*
Program 279: Producer Consumer Pipeline
Level: Level 06 - Advanced Projects
Folder: Level06_AdvancedProjects
File Name: Program279_ProducerConsumerPipeline.cs

Description: Builds a small producer-consumer pipeline with a blocking collection.

Sample Input:
No input

Example Output:
Processed 1
Processed 2
Processed 3

Explanation: BlockingCollection coordinates producers and consumers safely.
*/
using System;
using System.Collections.Concurrent;
using System.Threading.Tasks;

class Program279_ProducerConsumerPipeline
{
    static void Main()
    {
        using BlockingCollection<int> queue = new BlockingCollection<int>();

        Task producer = Task.Run(() =>
        {
            for (int i = 1; i <= 3; i++)
                queue.Add(i);
            queue.CompleteAdding();
        });

        Task consumer = Task.Run(() =>
        {
            foreach (int item in queue.GetConsumingEnumerable())
                Console.WriteLine($"Processed {item}");
        });

        Task.WaitAll(producer, consumer);
    }
}

