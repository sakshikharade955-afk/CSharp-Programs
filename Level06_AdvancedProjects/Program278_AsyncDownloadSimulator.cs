/*
Program 278: Async Download Simulator
Level: Level 06 - Advanced Projects
Folder: Level06_AdvancedProjects
File Name: Program278_AsyncDownloadSimulator.cs

Description: Simulates multiple asynchronous downloads.

Sample Input:
No input

Example Output:
Downloaded file-a
Downloaded file-b
Downloaded file-c

Explanation: Task.WhenAll runs independent asynchronous operations together.
*/
using System;
using System.Threading.Tasks;

class Program278_AsyncDownloadSimulator
{
    static async Task DownloadAsync(string name)
    {
        await Task.Delay(200);
        Console.WriteLine($"Downloaded {name}");
    }

    static async Task Main()
    {
        await Task.WhenAll(
            DownloadAsync("file-a"),
            DownloadAsync("file-b"),
            DownloadAsync("file-c"));
    }
}

