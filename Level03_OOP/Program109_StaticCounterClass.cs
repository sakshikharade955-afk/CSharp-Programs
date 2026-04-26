/*
Program 109: Static Counter Class
Level: Level 03 - OOP
Folder: Level03_OOP
File Name: Program109_StaticCounterClass.cs

Description: Counts how many objects are created using a static field.

Sample Input:
No input

Example Output:
Objects Created = 3

Explanation: Static members belong to the class itself and are shared by all objects.
*/
using System;

class CounterItem109
{
    public static int ObjectCount { get; private set; }

    public CounterItem109()
    {
        ObjectCount++;
    }
}

class Program109_StaticCounterClass
{
    static void Main()
    {
        CounterItem109 first = new CounterItem109();
        CounterItem109 second = new CounterItem109();
        CounterItem109 third = new CounterItem109();
        Console.WriteLine($"Objects Created = {CounterItem109.ObjectCount}");
    }
}

