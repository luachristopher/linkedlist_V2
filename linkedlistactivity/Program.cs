using System;
using System.Collections.Generic;

namespace linkedlistactivity
{
    class Program
    {
        static void Main(string[] args)
        {
            // ================================
            // Linked list declaration
            // ================================
            LinkedList<string> myClassmates = new LinkedList<string>();

            int listOfClassmates = 0; // to store validated number
            string input;             // to store raw user input

            // ================================
            // User input with validation
            // ================================
            while (true)
            {
                try
                {
                    Console.Clear();
                    Console.Write("How many classmates do you have? ");
                    input = Console.ReadLine();

                    // Check for null input
                    if (input == null)
                    {
                        Console.WriteLine("\nERROR: Input cannot be null.");
                        Console.WriteLine("Press any key to try again...");
                        Console.ReadKey();
                        continue; // retry
                    }

                    // Check for blank input
                    if (string.IsNullOrWhiteSpace(input))
                    {
                        Console.WriteLine("\nERROR: Input cannot be blank.");
                        Console.WriteLine("Press any key to try again...");
                        Console.ReadKey();
                        continue; // retry
                    }

                    // Numeric check
                    bool isNumber = true;
                    for (int i = 0; i < input.Length; i++)
                    {
                        if (input[i] < '0' || input[i] > '9')
                        {
                            isNumber = false;
                            break;
                        }
                    }

                    if (!isNumber)
                    {
                        Console.WriteLine("\nERROR: Numbers only are allowed.");
                        Console.WriteLine("Press any key to try again...");
                        Console.ReadKey();
                        continue; // retry
                    }

                    // Convert to integer after validation
                    listOfClassmates = int.Parse(input);

                    // Range validation
                    if (listOfClassmates < 5 || listOfClassmates > 10)
                    {
                        Console.WriteLine("\nERROR: Please enter a number between 5 and 10.");
                        Console.WriteLine("Press any key to try again...");
                        Console.ReadKey();
                        continue; // retry
                    }

                    // Valid input, break the loop
                    break;
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"\nERROR: An unexpected error occurred: {ex.Message}");
                    Console.WriteLine("Press any key to try again...");
                    Console.ReadKey();
                }
            }

            // ================================
            // Input classmates' names
            // ================================
            Console.Clear();
            Console.WriteLine("Enter the names of your classmates:");
            Console.WriteLine("Rules:");
            Console.WriteLine("1. Names cannot be blank");
            Console.WriteLine("2. Names cannot contain numbers");
            Console.WriteLine();

            for (int i = 0; i < listOfClassmates; i++)
            {
                string name;
                while (true)
                {
                    Console.Write("Classmate #{0}: ", i + 1);
                    name = Console.ReadLine();

                    // Check for null input
                    if (name == null)
                    {
                        Console.WriteLine("\nERROR: End of input detected (Ctrl+Z pressed).");
                        Console.WriteLine("Press any key to exit...");
                        Console.ReadKey();
                        return;
                    }

                    // Check for blank input
                    if (string.IsNullOrWhiteSpace(name))
                    {
                        Console.WriteLine("ERROR: Name cannot be blank. Please try again.");
                        Console.WriteLine();
                        continue;
                    }

                    // Check if name contains only spaces
                    string trimmedName = name.Trim();
                    if (trimmedName.Length == 0)
                    {
                        Console.WriteLine("ERROR: Name cannot be only spaces. Please try again.");
                        Console.WriteLine();
                        continue;
                    }

                    // Check for numbers in the name
                    bool hasNumber = false;
                    foreach (char c in trimmedName)
                    {
                        if (c >= '0' && c <= '9')
                        {
                            hasNumber = true;
                            break;
                        }
                    }

                    if (hasNumber)
                    {
                        Console.WriteLine("ERROR: Names cannot contain numbers. Please try again.");
                        Console.WriteLine();
                        continue;
                    }

                    // Valid name - break the loop
                    break;
                }
                myClassmates.AddLast(name.Trim());
            }

            // ================================
            // Display linked list
            // ================================
            Console.Clear();
            Console.WriteLine("\nList of your classmates:");

            // Using foreach to display
            bool first = true;
            foreach (string mate in myClassmates)
            {
                if (!first)
                {
                    Console.Write(" --> ");
                }
                Console.Write(mate);
                first = false;
            }
            Console.WriteLine(" --> Null");

            Console.WriteLine("\n\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}
