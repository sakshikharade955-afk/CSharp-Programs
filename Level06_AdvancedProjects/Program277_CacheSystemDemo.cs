/*
Program 277: Cache System Demo
Level: Level 06 - Advanced Projects
Folder: Level06_AdvancedProjects
File Name: Program277_CacheSystemDemo.cs

Description: Implements a simple in-memory cache with expiration timestamps.

Sample Input:
No input

Example Output:
Cache Hit: Profile Data

Explanation: Cached values are returned only when their expiration time has not passed.
*/
using System;
using System.Collections.Generic;

class CacheEntry277
{
    public string Value { get; set; } = string.Empty;
    public DateTime ExpiresAt { get; set; }
}

class Program277_CacheSystemDemo
{
    static void Main()
    {
        Dictionary<string, CacheEntry277> cache = new Dictionary<string, CacheEntry277>
        {
            ["profile"] = new CacheEntry277 { Value = "Profile Data", ExpiresAt = DateTime.Now.AddMinutes(5) }
        };

        if (cache.TryGetValue("profile", out CacheEntry277? entry) && entry.ExpiresAt > DateTime.Now)
            Console.WriteLine($"Cache Hit: {entry.Value}");
        else
            Console.WriteLine("Cache Miss");
    }
}

