/*
Program 283: Observer Pattern Stock Price
Level: Level 06 - Advanced Projects
Folder: Level06_AdvancedProjects
File Name: Program283_ObserverPatternStockPrice.cs

Description: Demonstrates observer-style notifications for stock price changes.

Sample Input:
No input

Example Output:
New stock price: 125.50

Explanation: Events allow subscribers to react when the publisher raises a notification.
*/
using System;

class StockTicker283
{
    public event Action<decimal>? PriceChanged;

    public void UpdatePrice(decimal price)
    {
        PriceChanged?.Invoke(price);
    }
}

class Program283_ObserverPatternStockPrice
{
    static void Main()
    {
        StockTicker283 ticker = new StockTicker283();
        ticker.PriceChanged += price => Console.WriteLine($"New stock price: {price:F2}");
        ticker.UpdatePrice(125.50m);
    }
}

