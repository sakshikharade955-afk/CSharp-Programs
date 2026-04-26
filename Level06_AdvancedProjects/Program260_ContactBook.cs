/*
Program 260: Contact Book
Level: Level 06 - Advanced Projects
Folder: Level06_AdvancedProjects
File Name: Program260_ContactBook.cs

Description: Manages a small contact book with add and search features.

Sample Input:
No input

Example Output:
Found: Asha - 555-0101

Explanation: A list of contact objects supports simple address-book style lookup.
*/
using System;
using System.Collections.Generic;
using System.Linq;

class Contact260
{
    public string Name { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
}

class Program260_ContactBook
{
    static void Main()
    {
        List<Contact260> contacts = new List<Contact260>
        {
            new Contact260 { Name = "Asha", Phone = "555-0101" },
            new Contact260 { Name = "Dev", Phone = "555-0102" }
        };

        Contact260? found = contacts.FirstOrDefault(contact => contact.Name == "Asha");
        Console.WriteLine(found == null ? "Contact not found." : $"Found: {found.Name} - {found.Phone}");
    }
}

