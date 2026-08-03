using System;

class Program2
{
    static void Main()
    {
        Console.Write("Enter First Number: ");
        double a = Convert.ToDouble(Console.ReadLine());

        Console.Write("Enter Second Number: ");
        double b = Convert.ToDouble(Console.ReadLine());

        Console.WriteLine("Sum = " + (a + b));
        Console.WriteLine("Difference = " + (a - b));
        Console.WriteLine("Product = " + (a * b)); 
        Console.WriteLine("Quotient = " + (a / b));
        Console.WriteLine("Remainder = " + (a % b));
    }
}