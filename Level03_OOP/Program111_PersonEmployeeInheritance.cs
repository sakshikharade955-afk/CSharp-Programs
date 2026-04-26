/*
Program 111: Person Employee Inheritance
Level: Level 03 - OOP
Folder: Level03_OOP
File Name: Program111_PersonEmployeeInheritance.cs

Description: Demonstrates inheritance by deriving Employee from Person.

Sample Input:
Meera
Developer

Example Output:
Name: Meera
Role: Developer

Explanation: The derived class reuses the Name property from the base class and adds its own Role property.
*/
using System;

class Person111
{
    public string Name { get; set; } = string.Empty;
}

class Employee111 : Person111
{
    public string Role { get; set; } = string.Empty;

    public void Display()
    {
        Console.WriteLine($"Name: {Name}");
        Console.WriteLine($"Role: {Role}");
    }
}

class Program111_PersonEmployeeInheritance
{
    static void Main()
    {
        Employee111 employee = new Employee111();
        Console.Write("Enter name: ");
        employee.Name = Console.ReadLine() ?? string.Empty;
        Console.Write("Enter role: ");
        employee.Role = Console.ReadLine() ?? string.Empty;
        employee.Display();
    }
}

