/*
Program 107: Product Discount Class
Level: Level 03 - OOP
Folder: Level03_OOP
File Name: Program107_ProductDiscountClass.cs

Description: Models a product and calculates its discounted price.

Sample Input:
Keyboard
1200
15

Example Output:
Product: Keyboard
Final Price = 1020.00

Explanation: Object methods can compute values from the object's own properties.
*/
using System;

class Product107
{
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public decimal DiscountPercent { get; set; }

    public decimal FinalPrice()
    {
        return Price - Price * DiscountPercent / 100;
    }
}

class Program107_ProductDiscountClass
{
    static void Main()
    {
        Product107 product = new Product107();
        Console.Write("Enter product name: ");
        product.Name = Console.ReadLine() ?? string.Empty;
        Console.Write("Enter price: ");
        product.Price = decimal.Parse(Console.ReadLine() ?? "0");
        Console.Write("Enter discount percentage: ");
        product.DiscountPercent = decimal.Parse(Console.ReadLine() ?? "0");
        Console.WriteLine($"Product: {product.Name}");
        Console.WriteLine($"Final Price = {product.FinalPrice():F2}");
    }
}

