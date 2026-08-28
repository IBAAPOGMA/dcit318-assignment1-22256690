using System;

class Program
{
    static void Main()
    {
        Console.Write("Enter your age: ");
        string input = Console.ReadLine();

        if (int.TryParse(input, out int age))
        {
            if (age < 0)
            {
                Console.WriteLine("Invalid age. Please enter a positive number.");
            }
            else
            {
                double price;

                if (age >= 65 || age <= 12)
                {
                    price = 7;
                }
                else
                {
                    price = 10;
                }

                Console.WriteLine($"Ticket price: GHC{price}");
            }
        }
        else
        {
            Console.WriteLine("Invalid input. Please enter a numeric value.");
        }
    }
}
