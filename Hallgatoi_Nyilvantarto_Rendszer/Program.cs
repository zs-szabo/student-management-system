using Hallgatoi_Nyilvantarto_Rendszer;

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
                Average = 4.2
            });

            manager.AddStudent(new Student
            {
                Name = "Anna",
                NeptunCode = "XYZ789",
                Average = 3.8
            });

            manager.SaveToFile("students.txt");

            Console.WriteLine("Saved to file.");

            manager.LoadFromFile("students.txt");

            Console.WriteLine("Loaded from file:");
            manager.ListStudents();
    }
}

