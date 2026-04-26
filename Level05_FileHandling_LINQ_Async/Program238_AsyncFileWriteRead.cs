/*
Program 238: Async File Write Read
Level: Level 05 - File Handling, LINQ & Async
Folder: Level05_FileHandling_LINQ_Async
File Name: Program238_AsyncFileWriteRead.cs

Description: Writes and reads a file asynchronously.

Sample Input:
No input

Example Output:
Async Content: Saved asynchronously

Explanation: File.WriteAllTextAsync and ReadAllTextAsync perform file operations asynchronously.
*/
using System;
using System.IO;
using System.Threading.Tasks;

class Program238_AsyncFileWriteRead
{
    static async Task Main()
    {
        await File.WriteAllTextAsync("async.txt", "Saved asynchronously");
        string content = await File.ReadAllTextAsync("async.txt");
        Console.WriteLine($"Async Content: {content}");
    }
}

