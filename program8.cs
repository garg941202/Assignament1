using System;

class Program8
{
    static void Main()
    {
        Console.Write("Enter Number: ");
        int n = Convert.ToInt32(Console.ReadLine());

        bool prime = true;

        if (n <= 1)
            prime = false;
        else
        {
            for (int i = 2; i <= n / 2; i++)
            {
                if (n % i == 0)
                {
                    prime = false;
                    break;
                }
            }
        }

        if (prime)
            Console.WriteLine("Prime");
        else
            Console.WriteLine("Not Prime");
    }
}