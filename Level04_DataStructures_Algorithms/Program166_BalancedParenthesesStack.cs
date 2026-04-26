/*
Program 166: Balanced Parentheses Stack
Level: Level 04 - Data Structures & Algorithms
Folder: Level04_DataStructures_Algorithms
File Name: Program166_BalancedParenthesesStack.cs

Description: Checks whether parentheses in an expression are balanced.

Sample Input:
(a+b)*(c+d)

Example Output:
Parentheses are balanced.

Explanation: Opening parentheses are pushed to a stack and matched when closing parentheses appear.
*/
using System;
using System.Collections.Generic;

class Program166_BalancedParenthesesStack
{
    static void Main()
    {
        Console.Write("Enter expression: ");
        string expression = Console.ReadLine() ?? string.Empty;
        Stack<char> stack = new Stack<char>();
        bool balanced = true;

        foreach (char character in expression)
        {
            if (character == '(')
                stack.Push(character);
            else if (character == ')')
            {
                if (stack.Count == 0)
                {
                    balanced = false;
                    break;
                }
                stack.Pop();
            }
        }

        balanced = balanced && stack.Count == 0;
        Console.WriteLine(balanced ? "Parentheses are balanced." : "Parentheses are not balanced.");
    }
}

