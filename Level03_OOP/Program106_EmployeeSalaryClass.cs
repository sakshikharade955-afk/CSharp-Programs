/*
Program 106: Employee Salary Class
Level: Level 03 - OOP
Folder: Level03_OOP
File Name: Program106_EmployeeSalaryClass.cs

Description: Calculates gross salary using an Employee class.

Sample Input:
Ravi
40000
5000
3000

Example Output:
Employee: Ravi
Gross Salary = 48000.00

Explanation: The object stores salary components and exposes a method for calculation.
*/
using System;

class Employee106
{
    public string Name { get; set; } = string.Empty;
    public decimal BasicSalary { get; set; }
    public decimal Allowance { get; set; }
    public decimal Bonus { get; set; }

    public decimal GrossSalary() => BasicSalary + Allowance + Bonus;
}

class Program106_EmployeeSalaryClass
{
    static void Main()
    {
        Employee106 employee = new Employee106();
        Console.Write("Enter employee name: ");
        employee.Name = Console.ReadLine() ?? string.Empty;
        Console.Write("Enter basic salary: ");
        employee.BasicSalary = decimal.Parse(Console.ReadLine() ?? "0");
        Console.Write("Enter allowance: ");
        employee.Allowance = decimal.Parse(Console.ReadLine() ?? "0");
        Console.Write("Enter bonus: ");
        employee.Bonus = decimal.Parse(Console.ReadLine() ?? "0");
        Console.WriteLine($"Employee: {employee.Name}");
        Console.WriteLine($"Gross Salary = {employee.GrossSalary():F2}");
    }
}

