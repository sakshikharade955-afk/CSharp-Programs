/*
Program 265: Employee Payroll System
Level: Level 06 - Advanced Projects
Folder: Level06_AdvancedProjects
File Name: Program265_EmployeePayrollSystem.cs

Description: Calculates payroll totals for multiple employees.

Sample Input:
No input

Example Output:
Total Payroll = 135000.00
Average Salary = 67500.00

Explanation: Payroll records are aggregated to produce company-level totals.
*/
using System;
using System.Collections.Generic;
using System.Linq;

class PayrollEmployee265
{
    public string Name { get; set; } = string.Empty;
    public decimal Salary { get; set; }
}

class Program265_EmployeePayrollSystem
{
    static void Main()
    {
        List<PayrollEmployee265> employees = new List<PayrollEmployee265>
        {
            new PayrollEmployee265 { Name = "Asha", Salary = 60000 },
            new PayrollEmployee265 { Name = "Dev", Salary = 75000 }
        };

        Console.WriteLine($"Total Payroll = {employees.Sum(employee => employee.Salary):F2}");
        Console.WriteLine($"Average Salary = {employees.Average(employee => employee.Salary):F2}");
    }
}

