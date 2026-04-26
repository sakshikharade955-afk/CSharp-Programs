/*
Program 083: Number Guessing Game
Level: Level 02 - Control Flow & Methods
Folder: Level02_ControlFlow_Methods
File Name: Program083_NumberGuessingGame.cs

Description: Lets the user guess a fixed secret number with hints.

Sample Input:
30
50
42

Example Output:
Too low.
Too high.
Correct! Attempts = 3

Explanation: A loop continues until the guessed number matches the secret number.
*/
using System;

class Program083_NumberGuessingGame
{
    static void Main()
    {
        const int secretNumber = 42;
        int attempts = 0;
        int guess;

        do
        {
            Console.Write("Enter your guess: ");
            guess = int.Parse(Console.ReadLine() ?? "0");
            attempts++;

            if (guess < secretNumber)
                Console.WriteLine("Too low.");
            else if (guess > secretNumber)
                Console.WriteLine("Too high.");
        } while (guess != secretNumber);

        Console.WriteLine($"Correct! Attempts = {attempts}");
    }
}

