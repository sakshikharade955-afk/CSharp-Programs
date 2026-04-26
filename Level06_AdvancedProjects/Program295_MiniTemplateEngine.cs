/*
Program 295: Mini Template Engine
Level: Level 06 - Advanced Projects
Folder: Level06_AdvancedProjects
File Name: Program295_MiniTemplateEngine.cs

Description: Replaces placeholders in a text template.

Sample Input:
No input

Example Output:
Hello Asha, your role is Developer.

Explanation: Placeholder replacement is a simple foundation for template rendering.
*/
using System;
using System.Collections.Generic;

class Program295_MiniTemplateEngine
{
    static void Main()
    {
        string template = "Hello {{Name}}, your role is {{Role}}.";
        Dictionary<string, string> values = new Dictionary<string, string>
        {
            ["Name"] = "Asha",
            ["Role"] = "Developer"
        };

        foreach (KeyValuePair<string, string> value in values)
            template = template.Replace("{{" + value.Key + "}}", value.Value);

        Console.WriteLine(template);
    }
}

