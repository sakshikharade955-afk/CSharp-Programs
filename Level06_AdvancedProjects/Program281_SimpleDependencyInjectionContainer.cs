/*
Program 281: Simple Dependency Injection Container
Level: Level 06 - Advanced Projects
Folder: Level06_AdvancedProjects
File Name: Program281_SimpleDependencyInjectionContainer.cs

Description: Implements a tiny service container for registering and resolving services.

Sample Input:
No input

Example Output:
Hello from registered service.

Explanation: A dictionary maps service types to factory functions.
*/
using System;
using System.Collections.Generic;

interface IGreetingService281
{
    void SayHello();
}

class GreetingService281 : IGreetingService281
{
    public void SayHello() => Console.WriteLine("Hello from registered service.");
}

class Container281
{
    private readonly Dictionary<Type, Func<object>> factories = new Dictionary<Type, Func<object>>();

    public void Register<T>(Func<T> factory) where T : class
    {
        factories[typeof(T)] = factory;
    }

    public T Resolve<T>() where T : class
    {
        return (T)factories[typeof(T)]();
    }
}

class Program281_SimpleDependencyInjectionContainer
{
    static void Main()
    {
        Container281 container = new Container281();
        container.Register<IGreetingService281>(() => new GreetingService281());
        container.Resolve<IGreetingService281>().SayHello();
    }
}

