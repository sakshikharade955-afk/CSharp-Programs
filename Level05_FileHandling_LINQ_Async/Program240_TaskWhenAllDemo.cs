/*
Program 240: Task WhenAll Demo
Level: Level 05 - File Handling, LINQ & Async
Folder: Level05_FileHandling_LINQ_Async
File Name: Program240_TaskWhenAllDemo.cs

Description: Runs multiple asynchronous operations and waits for all of them.

Sample Input:
No input

Example Output:
Results: 10, 20, 30

Explanation: Task.WhenAll completes when every supplied task has finished.
*/
using System;
using System.Threading.Tasks;

class Program240_TaskWhenAllDemo
{
    static async Task<int> GetValueAsync(int value)
    {
        await Task.Delay(200);
        return value;
    }

    static async Task Main()
    {
        int[] results = await Task.WhenAll(GetValueAsync(10), GetValueAsync(20), GetValueAsync(30));
        Console.WriteLine($"Results: {string.Join(", ", results)}");
    }
}

