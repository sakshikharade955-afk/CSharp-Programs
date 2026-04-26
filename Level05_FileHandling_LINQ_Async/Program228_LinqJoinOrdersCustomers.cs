/*
Program 228: LINQ Join Orders Customers
Level: Level 05 - File Handling, LINQ & Async
Folder: Level05_FileHandling_LINQ_Async
File Name: Program228_LinqJoinOrdersCustomers.cs

Description: Joins customer and order collections using LINQ.

Sample Input:
No input

Example Output:
Asha ordered Laptop
Dev ordered Mouse

Explanation: Join matches records from two collections using related key values.
*/
using System;
using System.Collections.Generic;
using System.Linq;

class Customer228
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
}

class Order228
{
    public int CustomerId { get; set; }
    public string Product { get; set; } = string.Empty;
}

class Program228_LinqJoinOrdersCustomers
{
    static void Main()
    {
        List<Customer228> customers = new List<Customer228>
        {
            new Customer228 { Id = 1, Name = "Asha" },
            new Customer228 { Id = 2, Name = "Dev" }
        };
        List<Order228> orders = new List<Order228>
        {
            new Order228 { CustomerId = 1, Product = "Laptop" },
            new Order228 { CustomerId = 2, Product = "Mouse" }
        };

        var result = customers.Join(orders, customer => customer.Id, order => order.CustomerId,
            (customer, order) => $"{customer.Name} ordered {order.Product}");

        foreach (string line in result)
            Console.WriteLine(line);
    }
}

