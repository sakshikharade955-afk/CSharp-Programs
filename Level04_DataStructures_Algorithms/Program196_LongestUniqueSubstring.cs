/*
Program 196: Longest Unique Substring
Level: Level 04 - Data Structures & Algorithms
Folder: Level04_DataStructures_Algorithms
File Name: Program196_LongestUniqueSubstring.cs

Description: Finds the length of the longest substring without repeating characters.

Sample Input:
abcabcbb

Example Output:
Longest Length = 3

Explanation: A sliding window expands and moves its start when a repeated character is found.
*/
using System;
using System.Collections.Generic;

class Program196_LongestUniqueSubstring
{
    static void Main()
    {
        Console.Write("Enter text: ");
        string text = Console.ReadLine() ?? string.Empty;
        Dictionary<char, int> lastSeen = new Dictionary<char, int>();
        int start = 0;
        int longest = 0;

        for (int end = 0; end < text.Length; end++)
        {
            char current = text[end];
            if (lastSeen.ContainsKey(current) && lastSeen[current] >= start)
                start = lastSeen[current] + 1;

            lastSeen[current] = end;
            longest = Math.Max(longest, end - start + 1);
        }

        Console.WriteLine($"Longest Length = {longest}");
    }
}

