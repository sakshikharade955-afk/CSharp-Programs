/*
Program 168: Dictionary Word Lookup
Level: Level 04 - Data Structures & Algorithms
Folder: Level04_DataStructures_Algorithms
File Name: Program168_DictionaryWordLookup.cs

Description: Looks up a word meaning using a Dictionary.

Sample Input:
algorithm

Example Output:
Meaning: A step-by-step problem-solving procedure.

Explanation: A Dictionary stores key-value pairs for fast lookup by key.
*/
using System;
using System.Collections.Generic;

class Program168_DictionaryWordLookup
{
    static void Main()
    {
        Dictionary<string, string> glossary = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            ["array"] = "A fixed-size indexed collection.",
            ["algorithm"] = "A step-by-step problem-solving procedure.",
            ["stack"] = "A last-in, first-out collection."
        };

        Console.Write("Enter word: ");
        string word = Console.ReadLine() ?? string.Empty;
        Console.WriteLine(glossary.TryGetValue(word, out string? meaning) ? $"Meaning: {meaning}" : "Word not found.");
    }
}

