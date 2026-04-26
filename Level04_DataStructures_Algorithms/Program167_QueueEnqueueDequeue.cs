/*
Program 167: Queue Enqueue Dequeue
Level: Level 04 - Data Structures & Algorithms
Folder: Level04_DataStructures_Algorithms
File Name: Program167_QueueEnqueueDequeue.cs

Description: Demonstrates queue enqueue, dequeue, and peek operations.

Sample Input:
No input

Example Output:
Next = Alice
Served = Alice
Next = Bob

Explanation: A queue follows first-in, first-out order.
*/
using System;
using System.Collections.Generic;

class Program167_QueueEnqueueDequeue
{
    static void Main()
    {
        Queue<string> queue = new Queue<string>();
        queue.Enqueue("Alice");
        queue.Enqueue("Bob");
        queue.Enqueue("Chirag");

        Console.WriteLine($"Next = {queue.Peek()}");
        Console.WriteLine($"Served = {queue.Dequeue()}");
        Console.WriteLine($"Next = {queue.Peek()}");
    }
}

