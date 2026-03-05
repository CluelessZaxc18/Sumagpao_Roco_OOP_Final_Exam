// See https://aka.ms/new-console-template for more information
using System;

class Program
{
    static void Main(string[] args)
    {
        int choice = 0;

        // Loop for the menu
        while (choice != 2)
        {
            Console.WriteLine("===== MENU =====");
            Console.WriteLine("1. Add Student");
            Console.WriteLine("2. Exit");
            Console.Write("Enter your choice: ");
            
            choice = int.Parse(Console.ReadLine());

            if (choice == 1)
            {
                int id;
                string name;
                int age;
                string course;

                Console.Write("Enter Student ID: ");
                id = int.Parse(Console.ReadLine());

                Console.Write("Enter Name: ");
                name = Console.ReadLine();

                Console.Write("Enter Age: ");
                age = int.Parse(Console.ReadLine());

                Console.Write("Enter Course: ");
                course = Console.ReadLine();

                Console.WriteLine("\nStudent Added Successfully!");
                Console.WriteLine("ID: " + id);
                Console.WriteLine("Name: " + name);
                Console.WriteLine("Age: " + age);
                Console.WriteLine("Course: " + course);
                Console.WriteLine();
            }
            else if (choice == 2)
            {
                Console.WriteLine("Program Ended.");
            }
            else
            {
                Console.WriteLine("Invalid choice. Try again.\n");
            }
        }
    }
}