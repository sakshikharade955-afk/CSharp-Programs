/*
Program 058: Alphabet Digit Symbol Check
Level: Level 02 - Control Flow & Methods
Folder: Level02_ControlFlow_Methods
File Name: Program058_AlphabetDigitSymbolCheck.cs

Description: Classifies a character as an alphabet, digit, or symbol.

Sample Input:
7

Example Output:
The character is a digit.

Explanation: Character helper methods such as char.IsLetter and char.IsDigit simplify classification.
*/
using System;

class Program058_AlphabetDigitSymbolCheck
{
    static void Main()
    {
        Console.Write("Enter a character: ");
        char value = char.Parse(Console.ReadLine() ?? " ");

        if (char.IsLetter(value))
            Console.WriteLine("The character is an alphabet.");
        else if (char.IsDigit(value))
            Console.WriteLine("The character is a digit.");
        else
            Console.WriteLine("The character is a symbol.");
    }
}

