/*
Program 138: Nested Class Demo
Level: Level 03 - OOP
Folder: Level03_OOP
File Name: Program138_NestedClassDemo.cs

Description: Demonstrates a nested class inside an outer class.

Sample Input:
No input

Example Output:
Engine started.

Explanation: Nested classes are useful when a helper type belongs closely to one containing type.
*/
using System;

class Vehicle138
{
    public class Engine
    {
        public void Start()
        {
            Console.WriteLine("Engine started.");
        }
    }
}

class Program138_NestedClassDemo
{
    static void Main()
    {
        Vehicle138.Engine engine = new Vehicle138.Engine();
        engine.Start();
    }
}

