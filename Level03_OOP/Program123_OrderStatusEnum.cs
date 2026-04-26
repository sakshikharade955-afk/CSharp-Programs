/*
Program 123: Order Status Enum
Level: Level 03 - OOP
Folder: Level03_OOP
File Name: Program123_OrderStatusEnum.cs

Description: Uses an enum to represent an order's status.

Sample Input:
2

Example Output:
Order Status = Shipped

Explanation: Enums give readable names to a limited set of related values.
*/
using System;

enum OrderStatus123
{
    Pending = 1,
    Shipped = 2,
    Delivered = 3,
    Cancelled = 4
}

class Order123
{
    public OrderStatus123 Status { get; set; }
}

class Program123_OrderStatusEnum
{
    static void Main()
    {
        Console.Write("Enter status number (1 Pending, 2 Shipped, 3 Delivered, 4 Cancelled): ");
        int value = int.Parse(Console.ReadLine() ?? "1");
        Order123 order = new Order123 { Status = (OrderStatus123)value };
        Console.WriteLine($"Order Status = {order.Status}");
    }
}

