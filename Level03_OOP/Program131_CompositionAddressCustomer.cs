/*
Program 131: Composition Address Customer
Level: Level 03 - OOP
Folder: Level03_OOP
File Name: Program131_CompositionAddressCustomer.cs

Description: Uses composition by placing an Address object inside a Customer object.

Sample Input:
Anil
Pune
411001

Example Output:
Anil lives in Pune - 411001

Explanation: Composition models a has-a relationship between objects.
*/
using System;

class Address131
{
    public string City { get; set; } = string.Empty;
    public string PostalCode { get; set; } = string.Empty;
}

class Customer131
{
    public string Name { get; set; } = string.Empty;
    public Address131 Address { get; set; } = new Address131();

    public void Display()
    {
        Console.WriteLine($"{Name} lives in {Address.City} - {Address.PostalCode}");
    }
}

class Program131_CompositionAddressCustomer
{
    static void Main()
    {
        Customer131 customer = new Customer131();
        Console.Write("Enter customer name: ");
        customer.Name = Console.ReadLine() ?? string.Empty;
        Console.Write("Enter city: ");
        customer.Address.City = Console.ReadLine() ?? string.Empty;
        Console.Write("Enter postal code: ");
        customer.Address.PostalCode = Console.ReadLine() ?? string.Empty;
        customer.Display();
    }
}

