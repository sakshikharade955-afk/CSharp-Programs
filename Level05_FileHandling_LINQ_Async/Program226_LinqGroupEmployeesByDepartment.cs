/*
Program 226: LINQ Group Employees By Department
Level: Level 05 - File Handling, LINQ & Async
Folder: Level05_FileHandling_LINQ_Async
File Name: Program226_LinqGroupEmployeesByDepartment.cs

Description: Groups employee names by department.

Sample Input:
No input

Example Output:
IT: Asha, Dev
HR: Meera

Explanation: GroupBy creates groups based on a selected key.
*/
using System;
using System.Collections.Generic;
using System.Linq;

class Employee226
{
    public string Name { get; set; } = string.Empty;
    public string Department { get; set; } = string.Empty;
}

class Program226_LinqGroupEmployeesByDepartment
{
    static void Main()
    {
        List<Employee226> employees = new List<Employee226>
        {
            new Employee226 { Name = "Asha", Department = "IT" },
            new Employee226 { Name = "Dev", Department = "IT" },
            new Employee226 { Name = "Meera", Department = "HR" }
        };

        var groups = employees.GroupBy(employee => employee.Department);
        foreach (var group in groups)
            Console.WriteLine($"{group.Key}: {string.Join(", ", group.Select(employee => employee.Name))}");
    }
}

