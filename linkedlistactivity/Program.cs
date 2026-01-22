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
            do
            {
                Console.Clear();
                Console.Write("How many classmates do you have? ");

                input = Console.ReadLine();

                // Check for blank input
                if (input == "")
                {
                    Console.WriteLine("\nERROR: Input cannot be blank.");
                    Console.WriteLine("Press any key to try again...");
                    Console.ReadKey();
                    continue; // retry
                }

                // Mother-C style numeric check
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

            } while (true);

            // ================================
            // Input classmates' names
            // ================================
            Console.Clear();
            Console.WriteLine("Enter the names of your classmates:");

            for (int i = 0; i < listOfClassmates; i++)
            {
                Console.Write("Classmate #{0}: ", i + 1);
                string name = Console.ReadLine();
                myClassmates.AddLast(name);
            }

            // ================================
            // Display linked list
            // ================================
            Console.Clear();
            Console.WriteLine("\nList of your classmates:");
            foreach (string mate in myClassmates)
            {
                Console.Write(mate + " --> ");
            }
            Console.WriteLine("Null");

            Console.ReadKey();
        }
    }
}
