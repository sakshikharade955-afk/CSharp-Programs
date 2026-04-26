/*
Program 165: Stack Push Pop Peek
Level: Level 04 - Data Structures & Algorithms
Folder: Level04_DataStructures_Algorithms
File Name: Program165_StackPushPopPeek.cs

Description: Demonstrates stack push, pop, and peek operations.

Sample Input:
No input

Example Output:
Top = 30
Removed = 30
New Top = 20

Explanation: A stack follows last-in, first-out order.
*/
using System;
using System.Collections.Generic;

class Program165_StackPushPopPeek
{
    static void Main()
    {
        Stack<int> stack = new Stack<int>();
        stack.Push(10);
        stack.Push(20);
        stack.Push(30);

        Console.WriteLine($"Top = {stack.Peek()}");
        Console.WriteLine($"Removed = {stack.Pop()}");
        Console.WriteLine($"New Top = {stack.Peek()}");
    }
}

