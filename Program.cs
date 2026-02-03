using System;
using System.Collections.Generic;
using System.Data;
// ================================

// Name: Christopher Richard S. Lua
// Activity 7: Linked List Activity

//REQUIREMENTS:
//Reuse your code from Activity 6, still in the procedural approach.
//Apply simple exception handling when asking how many names the user will input.
//Sort the elements from the linked list via an array
//Display all the elements from the linked list
//Capture the wrong user data entry to test the effectiveness of the exception handling.
//Capture also the correct user data entry
//Capture the displayed sorted elements of linked list

// ================================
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
            // Convert to Array and Sort
            // ================================
            Console.WriteLine("\n" + new string('=', 40));
            Console.WriteLine("CONVERTING AND SORTING PROCESS");
            Console.WriteLine(new string('=', 40));

            // Convert LinkedList to Array
            string[] classmatesArray = new string[myClassmates.Count];
            myClassmates.CopyTo(classmatesArray, 0);

            Console.WriteLine("\n[1] Elements copied from LinkedList to Array:");
            Console.WriteLine(new string('-', 40));
            for (int i = 0; i < classmatesArray.Length; i++)
            {
                Console.WriteLine($"  [{i}] {classmatesArray[i]}");
            }

            // Sort the array
            Array.Sort(classmatesArray);

            Console.WriteLine("\n[2] Array after sorting (alphabetical order):");
            Console.WriteLine(new string('-', 40));
            for (int i = 0; i < classmatesArray.Length; i++)
            {
                Console.WriteLine($"  [{i}] {classmatesArray[i]}");
            }

            // Clear the linked list and add sorted elements
            myClassmates.Clear();
            foreach (string name in classmatesArray)
            {
                myClassmates.AddLast(name);
            }

            Console.WriteLine("\n[3] Linked List has been updated with sorted names");
            Console.WriteLine(new string('-', 40));

            // ================================
            // Display linked list
            // ================================
            Console.Clear();
            Console.WriteLine("\n" + new string('=', 50));
            Console.WriteLine("FINAL SORTED LINKED LIST OF CLASSMATES");
            Console.WriteLine(new string('=', 50));

            // Display count
            Console.WriteLine($"\nTotal Classmates: {myClassmates.Count}\n");

            // Using foreach to display with arrow notation
            bool first = true;
            foreach (string mate in myClassmates)
            {
                if (!first)
                {
                    Console.Write(" -> ");
                }
                Console.Write($"[{mate}]");
                first = false;
            }
            Console.WriteLine(" -> NULL");

            // Alternative display with indices
            Console.WriteLine("\n" + new string('=', 50));
            Console.WriteLine("FINAL ARRAY LIST OF CLASSMATES");
            Console.WriteLine(new string('=', 50));
            int index = 1;
            foreach (string mate in myClassmates)
            {
                Console.WriteLine($"  {index}. {mate}");
                index++;
            }

            Console.WriteLine("\n" + new string('=', 50));
            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}