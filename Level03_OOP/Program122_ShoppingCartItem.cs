/*
Program 122: Shopping Cart Item
Level: Level 03 - OOP
Folder: Level03_OOP
File Name: Program122_ShoppingCartItem.cs

Description: Represents a shopping cart item and calculates its line total.

Sample Input:
Mouse
750
2

Example Output:
Mouse Line Total = 1500.00

Explanation: The item object combines unit price and quantity into a useful calculated value.
*/
using System;

class CartItem122
{
    public string Name { get; set; } = string.Empty;
    public decimal UnitPrice { get; set; }
    public int Quantity { get; set; }

    public decimal LineTotal() => UnitPrice * Quantity;
}

class Program122_ShoppingCartItem
{
    static void Main()
    {
        CartItem122 item = new CartItem122();
        Console.Write("Enter item name: ");
        item.Name = Console.ReadLine() ?? string.Empty;
        Console.Write("Enter unit price: ");
        item.UnitPrice = decimal.Parse(Console.ReadLine() ?? "0");
        Console.Write("Enter quantity: ");
        item.Quantity = int.Parse(Console.ReadLine() ?? "0");
        Console.WriteLine($"{item.Name} Line Total = {item.LineTotal():F2}");
    }
}

