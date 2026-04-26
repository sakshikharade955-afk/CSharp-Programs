/*
Program 113: Method Overriding Animals
Level: Level 03 - OOP
Folder: Level03_OOP
File Name: Program113_MethodOverridingAnimals.cs

Description: Demonstrates method overriding with animal sounds.

Sample Input:
No input

Example Output:
Generic animal sound
Dog barks

Explanation: The derived class overrides a virtual base method to provide specialized behavior.
*/
using System;

class Animal113
{
    public virtual void Speak()
    {
        Console.WriteLine("Generic animal sound");
    }
}

class Dog113 : Animal113
{
    public override void Speak()
    {
        Console.WriteLine("Dog barks");
    }
}

class Program113_MethodOverridingAnimals
{
    static void Main()
    {
        Animal113 animal = new Animal113();
        Animal113 dog = new Dog113();
        animal.Speak();
        dog.Speak();
    }
}

