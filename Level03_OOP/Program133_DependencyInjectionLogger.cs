/*
Program 133: Dependency Injection Logger
Level: Level 03 - OOP
Folder: Level03_OOP
File Name: Program133_DependencyInjectionLogger.cs

Description: Passes a logger dependency into a service through its constructor.

Sample Input:
No input

Example Output:
LOG: Order processed successfully.

Explanation: Constructor injection provides required collaborators from outside the class.
*/
using System;

interface ILogger133
{
    void Log(string message);
}

class ConsoleLogger133 : ILogger133
{
    public void Log(string message)
    {
        Console.WriteLine($"LOG: {message}");
    }
}

class OrderService133
{
    private readonly ILogger133 logger;

    public OrderService133(ILogger133 logger)
    {
        this.logger = logger;
    }

    public void ProcessOrder()
    {
        logger.Log("Order processed successfully.");
    }
}

class Program133_DependencyInjectionLogger
{
    static void Main()
    {
        OrderService133 service = new OrderService133(new ConsoleLogger133());
        service.ProcessOrder();
    }
}

