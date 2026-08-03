using System;

class Program9
{
    static void Main()
    {
        Console.Write("Enter Number: ");
        int num = Convert.ToInt32(Console.ReadLine());

        int original = num;
        int reverse = 0;

        while (num > 0)
        {
            int rem = num % 10;
            reverse = reverse * 10 + rem;
            num /= 10;
        }

        if (original == reverse)
            Console.WriteLine("Palindrome Number");
        else
            Console.WriteLine("Not a Palindrome Number");
    }
}