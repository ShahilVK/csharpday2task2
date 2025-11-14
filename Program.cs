using System;

class Program
{
    static void Main()
    {
        Console.Write("Enter the number of rows (half of diamond): ");
        int n = int.Parse(Console.ReadLine());

        // Upper half of diamond
        for (int i = 1; i <= n; i++)
        {
            // Print spaces
            for (int s = 1; s <= n - i; s++)
                Console.Write(" ");

            // Print stars
            for (int j = 1; j <= (2 * i - 1); j++)
                Console.Write("*");

            Console.WriteLine();
        }

        // Lower half of diamond
        for (int i = n - 1; i >= 1; i--)
        {
            // Print spaces
            for (int s = 1; s <= n - i; s++)
                Console.Write(" ");

            // Print stars
            for (int j = 1; j <= (2 * i - 1); j++)
                Console.Write("*");

            Console.WriteLine();
        }
    }
}
