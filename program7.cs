using System;

class Program7
{
    static void Main()
    {
        Console.Write("Enter Number: ");
        int n = Convert.ToInt32(Console.ReadLine());

        long fact = 1;

        for (int i = 1; i <= n; i++)
        {
            fact *= i;
        }

        Console.WriteLine("Factorial = " + fact);
    }
}