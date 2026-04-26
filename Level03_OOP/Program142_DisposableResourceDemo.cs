/*
Program 142: Disposable Resource Demo
Level: Level 03 - OOP
Folder: Level03_OOP
File Name: Program142_DisposableResourceDemo.cs

Description: Demonstrates IDisposable with a simulated resource.

Sample Input:
No input

Example Output:
Resource opened.
Resource used.
Resource disposed.

Explanation: IDisposable provides a standard cleanup pattern for objects that hold resources.
*/
using System;

class DemoResource142 : IDisposable
{
    public DemoResource142()
    {
        Console.WriteLine("Resource opened.");
    }

    public void Use()
    {
        Console.WriteLine("Resource used.");
    }

    public void Dispose()
    {
        Console.WriteLine("Resource disposed.");
    }
}

class Program142_DisposableResourceDemo
{
    static void Main()
    {
        using DemoResource142 resource = new DemoResource142();
        resource.Use();
    }
}

