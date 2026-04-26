/*
Program 057: Vowel Consonant Check
Level: Level 02 - Control Flow & Methods
Folder: Level02_ControlFlow_Methods
File Name: Program057_VowelConsonantCheck.cs

Description: Determines whether an alphabetic character is a vowel or consonant.

Sample Input:
e

Example Output:
e is a vowel.

Explanation: A switch expression compares the lowercase character against the five vowels.
*/
using System;

class Program057_VowelConsonantCheck
{
    static void Main()
    {
        Console.Write("Enter a letter: ");
        char letter = char.ToLower(char.Parse(Console.ReadLine() ?? "a"));

        if (!char.IsLetter(letter))
            Console.WriteLine("Input is not a letter.");
        else
            Console.WriteLine("aeiou".Contains(letter) ? $"{letter} is a vowel." : $"{letter} is a consonant.");
    }
}

