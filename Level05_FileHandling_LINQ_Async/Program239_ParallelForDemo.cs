/*
Program 239: Parallel For Demo
Level: Level 05 - File Handling, LINQ & Async
Folder: Level05_FileHandling_LINQ_Async
File Name: Program239_ParallelForDemo.cs

Description: Uses Parallel.For to calculate squares.

Sample Input:
No input

Example Output:
1 squared = 1
2 squared = 4
...

Explanation: Parallel.For can process independent loop iterations concurrently.
*/
using System;
using System.Threading.Tasks;

class Program239_ParallelForDemo
{
    static void Main()
    {
        Parallel.For(1, 6, number =>
        {
            Console.WriteLine($"{number} squared = {number * number}");
        });
    }
}

