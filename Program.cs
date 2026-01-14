using System;

namespace Read_n_number_of_values_in_an_array_and_display_it_in_reverse_order_
{
    internal class Program
    {
        static void Main(string[] args)
        {
            bool exit = false;

            while (!exit)
            {
                Console.Clear();
                Console.WriteLine("=== Main Menu ===");
                Console.WriteLine("1. Reverse Numbers");
                Console.WriteLine("2. Exit");
                Console.Write("Enter your choice: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        ReverseNumbers(); // Call your existing code
                        break;
                    case "2":
                        exit = true;
                        Console.WriteLine("Goodbye!");
                        break;
                    default:
                        Console.WriteLine("Invalid choice. Press any key to try again.");
                        Console.ReadKey();
                        break;
                }
            }
        }

        static void ReverseNumbers()
        {
            Console.Clear();
            // Your existing code starts here
            Console.WriteLine("Hello, Welcome to my number display :)");
            Console.WriteLine();
            Console.WriteLine();
            Console.WriteLine("Please enter the number of values you would like to input to see them in reverse order: ");

            int n = int.Parse(Console.ReadLine());
            double[] numbers = new double[n];

            Console.WriteLine($"Please enter {n} numbers: ");
            for (int i = 0; i < n; i++)
            {
                numbers[i] = double.Parse(Console.ReadLine());
            }

            Console.WriteLine("The numbers in reverse order are: ");
            for (int i = n - 1; i >= 0; i--)
            {
                Console.WriteLine(numbers[i]);
            }

            // The “go back” part
            Console.WriteLine("\nIf you would like to go back to the previous menu, please press any key.");
            Console.ReadKey();
        }
    }
}