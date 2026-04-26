/*
Program 245: Timer Callback Demo
Level: Level 05 - File Handling, LINQ & Async
Folder: Level05_FileHandling_LINQ_Async
File Name: Program245_TimerCallbackDemo.cs

Description: Uses a timer callback to run code after a short delay.

Sample Input:
No input

Example Output:
Timer fired.

Explanation: System.Threading.Timer invokes a callback after the specified due time.
*/
using System;
using System.Threading;

class Program245_TimerCallbackDemo
{
    static void Main()
    {
        using ManualResetEvent done = new ManualResetEvent(false);
        using Timer timer = new Timer(_ =>
        {
            Console.WriteLine("Timer fired.");
            done.Set();
        }, null, 300, Timeout.Infinite);

        done.WaitOne();
    }
}

