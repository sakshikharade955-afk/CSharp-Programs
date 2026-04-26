/*
Program 218: Simple JSON Like Writer
Level: Level 05 - File Handling, LINQ & Async
Folder: Level05_FileHandling_LINQ_Async
File Name: Program218_SimpleJsonLikeWriter.cs

Description: Writes a simple JSON-like text object to a file.

Sample Input:
No input

Example Output:
profile.json written.

Explanation: Text files can store structured data formats such as JSON.
*/
using System;
using System.IO;

class Program218_SimpleJsonLikeWriter
{
    static void Main()
    {
        string json = "{\n  \"name\": \"Asha\",\n  \"role\": \"Developer\"\n}";
        File.WriteAllText("profile.json", json);
        Console.WriteLine("profile.json written.");
    }
}

