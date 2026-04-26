/*
Program 253: Multithreading Demo
Level: Level 06 - Advanced Projects
Folder: Level06_AdvancedProjects
File Name: Program253_MultithreadingDemo.cs

Description: Starts two threads that perform work concurrently.

Sample Input:
No input

Example Output:
Worker A step 1
Worker B step 1
...

Explanation: Thread objects run methods independently, and Join waits for them to finish.
*/
using System;
using System.Threading;

class Program253_MultithreadingDemo
{
    static void Work(string name)
    {
        for (int i = 1; i <= 3; i++)
        {
            Console.WriteLine($"{name} step {i}");
            Thread.Sleep(100);
        }
    }

    static void Main()
    {
        Thread workerA = new Thread(() => Work("Worker A"));
        Thread workerB = new Thread(() => Work("Worker B"));
        workerA.Start();
        workerB.Start();
        workerA.Join();
        workerB.Join();
        Console.WriteLine("All threads completed.");
    }
}

