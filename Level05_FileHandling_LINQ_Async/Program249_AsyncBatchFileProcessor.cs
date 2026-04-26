/*
Program 249: Async Batch File Processor
Level: Level 05 - File Handling, LINQ & Async
Folder: Level05_FileHandling_LINQ_Async
File Name: Program249_AsyncBatchFileProcessor.cs

Description: Reads multiple files asynchronously and reports their lengths.

Sample Input:
No input

Example Output:
file1.txt length = 5
file2.txt length = 11

Explanation: Multiple file read tasks are started and awaited together.
*/
using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

class Program249_AsyncBatchFileProcessor
{
    static async Task Main()
    {
        Directory.CreateDirectory("BatchFiles");
        File.WriteAllText(Path.Combine("BatchFiles", "file1.txt"), "Hello");
        File.WriteAllText(Path.Combine("BatchFiles", "file2.txt"), "Hello World");

        var tasks = Directory.GetFiles("BatchFiles", "*.txt")
            .Select(async path => new { Name = Path.GetFileName(path), Length = (await File.ReadAllTextAsync(path)).Length });

        var results = await Task.WhenAll(tasks);
        foreach (var result in results)
            Console.WriteLine($"{result.Name} length = {result.Length}");
    }
}

