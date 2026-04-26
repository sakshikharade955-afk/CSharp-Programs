/*
Program 254: Console Number Guessing Game
Level: Level 06 - Advanced Projects
Folder: Level06_AdvancedProjects
File Name: Program254_ConsoleNumberGuessingGame.cs

Description: Implements a small console game where the user guesses a secret number.

Sample Input:
25
50
42

Example Output:
Too low
Too high
Correct in 3 attempts

Explanation: The game loop gives feedback until the user enters the correct value.
*/
using System;

class Program254_ConsoleNumberGuessingGame
{
    static void Main()
    {
        const int secret = 42;
        int attempts = 0;
        int guess;

        do
        {
            Console.Write("Guess the number: ");
            guess = int.Parse(Console.ReadLine() ?? "0");
            attempts++;
            if (guess < secret)
                Console.WriteLine("Too low");
            else if (guess > secret)
                Console.WriteLine("Too high");
        } while (guess != secret);

        Console.WriteLine($"Correct in {attempts} attempts");
    }
}

