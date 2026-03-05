using System;

class Program
{
    static void Main(string[] args)
    {
        int choice = 0;

        // Menu loop
        while (choice != 2)
        {
            Console.WriteLine("==== MENU ====");
            Console.WriteLine("1. Add Instructor");
            Console.WriteLine("2. Exit");
            Console.Write("Enter your choice: ");
            choice = int.Parse(Console.ReadLine());

            if (choice == 1)
            {
                int id;
                string name;
                int age;
                string dept;
                double salary;

                Console.Write("Enter Instructor ID: ");
                id = int.Parse(Console.ReadLine());

                Console.Write("Enter Name: ");
                name = Console.ReadLine();

                Console.Write("Enter Age: ");
                age = int.Parse(Console.ReadLine());

                Console.Write("Enter Department: ");
                dept = Console.ReadLine();

                Console.Write("Enter Salary: ");
                salary = double.Parse(Console.ReadLine());

                Console.WriteLine("\nInstructor Information:");
                Console.WriteLine("ID: " + id);
                Console.WriteLine("Name: " + name);
                Console.WriteLine("Age: " + age);
                Console.WriteLine("Department: " + dept);
                Console.WriteLine("Salary: " + salary);
                Console.WriteLine();
            }
            else if (choice == 2)
            {
                Console.WriteLine("Exiting program...");
            }
            else
            {
                Console.WriteLine("Invalid choice. Try again.\n");
            }
        }
    }
}