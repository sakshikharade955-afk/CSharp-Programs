/*
Program 169: Character Frequency Dictionary
Level: Level 04 - Data Structures & Algorithms
Folder: Level04_DataStructures_Algorithms
File Name: Program169_CharacterFrequencyDictionary.cs

Description: Counts the frequency of each character in a string.

Sample Input:
banana

Example Output:
b = 1
a = 3
n = 2

Explanation: A dictionary maps each character to its occurrence count.
*/
using System;
using System.Collections.Generic;

class Program169_CharacterFrequencyDictionary
{
    static void Main()
    {
        Console.Write("Enter text: ");
        string text = Console.ReadLine() ?? string.Empty;
        Dictionary<char, int> frequency = new Dictionary<char, int>();

        foreach (char character in text)
        {
            if (!frequency.ContainsKey(character))
                frequency[character] = 0;
            frequency[character]++;
        }

        foreach (KeyValuePair<char, int> item in frequency)
            Console.WriteLine($"{item.Key} = {item.Value}");
    }
}

