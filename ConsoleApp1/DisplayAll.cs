using System;

class Program
{
    static void Main(string[] args)
    {
        int choice = 0;

        // Menu loop
        while (choice != 3)
        {
            Console.WriteLine("===== MENU =====");
            Console.WriteLine("1. Add Student");
            Console.WriteLine("2. Add Instructor");
            Console.WriteLine("3. Exit");
            Console.Write("Enter your choice: ");

            choice = int.Parse(Console.ReadLine());
            Console.WriteLine();

            // ADD STUDENT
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

            // ADD INSTRUCTOR
            else if (choice == 2)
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

                Console.WriteLine("\nInstructor Added Successfully!");
                Console.WriteLine("ID: " + id);
                Console.WriteLine("Name: " + name);
                Console.WriteLine("Age: " + age);
                Console.WriteLine("Department: " + dept);
                Console.WriteLine("Salary: " + salary);
                Console.WriteLine();
            }

            // EXIT
            else if (choice == 3)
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