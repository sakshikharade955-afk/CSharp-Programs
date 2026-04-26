/*
Program 255: Student CRUD System
Level: Level 06 - Advanced Projects
Folder: Level06_AdvancedProjects
File Name: Program255_StudentCrudSystem.cs

Description: Demonstrates create, read, update, and delete operations for student records.

Sample Input:
No input

Example Output:
Created: Asha
Updated: Asha Patel
Remaining Students = 0

Explanation: A List stores records and methods perform CRUD-style operations.
*/
using System;
using System.Collections.Generic;

class Student255
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
}

class StudentRepository255
{
    private readonly List<Student255> students = new List<Student255>();

    public void Add(Student255 student) => students.Add(student);
    public Student255? Find(int id) => students.Find(student => student.Id == id);
    public void Delete(int id) => students.RemoveAll(student => student.Id == id);
    public int Count => students.Count;
}

class Program255_StudentCrudSystem
{
    static void Main()
    {
        StudentRepository255 repository = new StudentRepository255();
        repository.Add(new Student255 { Id = 1, Name = "Asha" });
        Console.WriteLine("Created: " + repository.Find(1)?.Name);

        Student255? student = repository.Find(1);
        if (student != null)
            student.Name = "Asha Patel";
        Console.WriteLine("Updated: " + repository.Find(1)?.Name);

        repository.Delete(1);
        Console.WriteLine($"Remaining Students = {repository.Count}");
    }
}

