/*
Program 213: FileInfo Metadata
Level: Level 05 - File Handling, LINQ & Async
Folder: Level05_FileHandling_LINQ_Async
File Name: Program213_FileInfoMetadata.cs

Description: Displays basic metadata for a file.

Sample Input:
No input

Example Output:
Name: metadata.txt
Size: 13 bytes

Explanation: FileInfo exposes file properties such as name, length, and creation time.
*/
using System;
using System.IO;

class Program213_FileInfoMetadata
{
    static void Main()
    {
        File.WriteAllText("metadata.txt", "File metadata");
        FileInfo info = new FileInfo("metadata.txt");
        Console.WriteLine($"Name: {info.Name}");
        Console.WriteLine($"Size: {info.Length} bytes");
    }
}

