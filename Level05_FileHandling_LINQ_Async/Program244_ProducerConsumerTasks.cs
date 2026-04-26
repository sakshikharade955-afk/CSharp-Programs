/*
Program 244: Producer Consumer Tasks
Level: Level 05 - File Handling, LINQ & Async
Folder: Level05_FileHandling_LINQ_Async
File Name: Program244_ProducerConsumerTasks.cs

Description: Simulates producer and consumer tasks using a thread-safe queue.

Sample Input:
No input

Example Output:
Consumed: Item 1
Consumed: Item 2
Consumed: Item 3

Explanation: One task produces queue items while another consumes them after production completes.
*/
using System;
using System.Collections.Concurrent;
using System.Threading.Tasks;

class Program244_ProducerConsumerTasks
{
    static async Task Main()
    {
        ConcurrentQueue<string> queue = new ConcurrentQueue<string>();

        await Task.Run(() =>
        {
            for (int i = 1; i <= 3; i++)
                queue.Enqueue($"Item {i}");
        });

        await Task.Run(() =>
        {
            while (queue.TryDequeue(out string? item))
                Console.WriteLine($"Consumed: {item}");
        });
    }
}

