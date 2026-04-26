/*
Program 297: Health Check Dashboard
Level: Level 06 - Advanced Projects
Folder: Level06_AdvancedProjects
File Name: Program297_HealthCheckDashboard.cs

Description: Displays health status for multiple application services.

Sample Input:
No input

Example Output:
Database: Healthy
API: Healthy
Cache: Degraded

Explanation: Service health checks are represented as named status records.
*/
using System;
using System.Collections.Generic;

class ServiceHealth297
{
    public string Name { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
}

class Program297_HealthCheckDashboard
{
    static void Main()
    {
        List<ServiceHealth297> services = new List<ServiceHealth297>
        {
            new ServiceHealth297 { Name = "Database", Status = "Healthy" },
            new ServiceHealth297 { Name = "API", Status = "Healthy" },
            new ServiceHealth297 { Name = "Cache", Status = "Degraded" }
        };

        foreach (ServiceHealth297 service in services)
            Console.WriteLine($"{service.Name}: {service.Status}");
    }
}

