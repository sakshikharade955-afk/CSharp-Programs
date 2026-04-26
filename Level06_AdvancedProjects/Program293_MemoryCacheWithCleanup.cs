/*
Program 293: Memory Cache With Cleanup
Level: Level 06 - Advanced Projects
Folder: Level06_AdvancedProjects
File Name: Program293_MemoryCacheWithCleanup.cs

Description: Removes expired entries from a simple memory cache.

Sample Input:
No input

Example Output:
Cache Count = 1

Explanation: Expired keys are identified first and then removed from the dictionary.
*/
using System;
using System.Collections.Generic;
using System.Linq;

class CacheItem293
{
    public string Value { get; set; } = string.Empty;
    public DateTime ExpiresAt { get; set; }
}

class Program293_MemoryCacheWithCleanup
{
    static void Main()
    {
        Dictionary<string, CacheItem293> cache = new Dictionary<string, CacheItem293>
        {
            ["active"] = new CacheItem293 { Value = "A", ExpiresAt = DateTime.Now.AddMinutes(1) },
            ["expired"] = new CacheItem293 { Value = "B", ExpiresAt = DateTime.Now.AddMinutes(-1) }
        };

        foreach (string key in cache.Where(pair => pair.Value.ExpiresAt < DateTime.Now).Select(pair => pair.Key).ToList())
            cache.Remove(key);

        Console.WriteLine($"Cache Count = {cache.Count}");
    }
}

