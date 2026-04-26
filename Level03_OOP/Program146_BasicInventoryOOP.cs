/*
Program 146: Basic Inventory OOP
Level: Level 03 - OOP
Folder: Level03_OOP
File Name: Program146_BasicInventoryOOP.cs

Description: Updates inventory quantity using object methods.

Sample Input:
10
5
3

Example Output:
Final Stock = 12

Explanation: The inventory item object owns stock changes through AddStock and Sell methods.
*/
using System;

class InventoryItem146
{
    public int Quantity { get; private set; }

    public InventoryItem146(int initialQuantity)
    {
        Quantity = initialQuantity;
    }

    public void AddStock(int quantity) => Quantity += quantity;

    public void Sell(int quantity)
    {
        if (quantity <= Quantity)
            Quantity -= quantity;
    }
}

class Program146_BasicInventoryOOP
{
    static void Main()
    {
        Console.Write("Enter initial stock: ");
        int initial = int.Parse(Console.ReadLine() ?? "0");
        Console.Write("Enter stock to add: ");
        int added = int.Parse(Console.ReadLine() ?? "0");
        Console.Write("Enter stock to sell: ");
        int sold = int.Parse(Console.ReadLine() ?? "0");
        InventoryItem146 item = new InventoryItem146(initial);
        item.AddStock(added);
        item.Sell(sold);
        Console.WriteLine($"Final Stock = {item.Quantity}");
    }
}

