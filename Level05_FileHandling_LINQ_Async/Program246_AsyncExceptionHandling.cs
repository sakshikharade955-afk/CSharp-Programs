/*
Program 246: Async Exception Handling
Level: Level 05 - File Handling, LINQ & Async
Folder: Level05_FileHandling_LINQ_Async
File Name: Program246_AsyncExceptionHandling.cs

Description: Handles an exception thrown from an asynchronous method.

Sample Input:
No input

Example Output:
Handled Error: Simulated async failure

Explanation: Exceptions from awaited tasks can be caught with regular try-catch blocks.
*/
using System;
using System.Threading.Tasks;

class Program246_AsyncExceptionHandling
{
    static async Task FailAsync()
    {
        await Task.Delay(100);
        throw new InvalidOperationException("Simulated async failure");
    }

    static async Task Main()
    {
        try
        {
            await FailAsync();
        }
        catch (InvalidOperationException ex)
        {
            Console.WriteLine($"Handled Error: {ex.Message}");
        }
    }
}

