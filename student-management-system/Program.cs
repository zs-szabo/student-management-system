using System;

namespace student_management_system
{

    class Program
    {
        static void Main(string[] args)
        {
            if (File.Exists("students.txt"))
            {
                File.Delete("students.txt");
            }

            StudentManager manager = new StudentManager();

            manager.AddStudent(new Student
            {
                Name = "Peti",
                NeptunCode = "ABC123",
                Average = 4.2,
                Age = 21
            });

            manager.AddStudent(new Student
            {
                Name = "Anna",
                NeptunCode = "XYZ789",
                Average = 3.8,
                Age = 23
            });

            manager.SaveToFile("students.txt");

            Console.WriteLine("Saved to file.");

            manager.LoadFromFile("students.txt");

            Console.WriteLine("Loaded from file:");
            manager.ListStudents();

            Console.WriteLine($"Average age: {manager.GetAverageAge():0.00}");
        }
    }
}

