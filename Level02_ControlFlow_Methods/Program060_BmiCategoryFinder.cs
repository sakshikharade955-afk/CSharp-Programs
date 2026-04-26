/*
Program 060: BMI Category Finder
Level: Level 02 - Control Flow & Methods
Folder: Level02_ControlFlow_Methods
File Name: Program060_BmiCategoryFinder.cs

Description: Calculates BMI and displays the matching health category.

Sample Input:
70
1.75

Example Output:
BMI = 22.86
Category = Normal

Explanation: The BMI result is compared against common category thresholds.
*/
using System;

class Program060_BmiCategoryFinder
{
    static void Main()
    {
        Console.Write("Enter weight in kilograms: ");
        double weight = double.Parse(Console.ReadLine() ?? "0");
        Console.Write("Enter height in meters: ");
        double height = double.Parse(Console.ReadLine() ?? "1");
        double bmi = weight / (height * height);

        string category = bmi < 18.5 ? "Underweight" :
            bmi < 25 ? "Normal" :
            bmi < 30 ? "Overweight" : "Obese";

        Console.WriteLine($"BMI = {bmi:F2}");
        Console.WriteLine($"Category = {category}");
    }
}

