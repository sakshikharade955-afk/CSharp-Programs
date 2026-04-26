/*
Program 241: Task Cancellation Demo
Level: Level 05 - File Handling, LINQ & Async
Folder: Level05_FileHandling_LINQ_Async
File Name: Program241_TaskCancellationDemo.cs

Description: Demonstrates cancelling an asynchronous operation.

Sample Input:
No input

Example Output:
Operation cancelled.

Explanation: CancellationToken allows cooperative cancellation of running tasks.
*/
using System;
using System.Threading;
using System.Threading.Tasks;

class Program241_TaskCancellationDemo
{
    static async Task LongOperationAsync(CancellationToken token)
    {
        for (int i = 1; i <= 5; i++)
        {
            token.ThrowIfCancellationRequested();
            await Task.Delay(300, token);
        }
    }

    static async Task Main()
    {
        using CancellationTokenSource source = new CancellationTokenSource();
        source.CancelAfter(500);

        try
        {
            await LongOperationAsync(source.Token);
            Console.WriteLine("Operation completed.");
        }
        catch (OperationCanceledException)
        {
            Console.WriteLine("Operation cancelled.");
        }
    }
}

