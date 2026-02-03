using System;
using System.Text;
using System.Collections.Generic;
using System.IO;
using System.Globalization;
using System.Linq;




namespace student_management_system
{
    public class StudentManager
    {
        private List<Student> students = new List<Student>();

        public void AddStudent(Student student)
        {
            students.Add(student);
        }

        public void ListStudents()
        {
            foreach (Student s in students)
            {
                Console.WriteLine(s);
            }
        }

        public double GetAverageAge()
        {
            if (students.Count == 0)
                return 0;

            return students.Average(s => s.Age);
        }


        public void SaveToFile(string path)
        {
            try
            {
                using (StreamWriter writer = new StreamWriter(path))
                {
                    foreach (Student s in students)
                    {
                        writer.WriteLine(s.ToString());
                    }
                }
            }
            catch (Exception ex)
            {
                    Console.WriteLine("Error while saving" + ex.Message);   
            }
        }

        public void LoadFromFile(string path) 
        {
            try
            {
                students.Clear();
                using (StreamReader reader = new StreamReader(path))
                {
                    string line;

                    while ((line = reader.ReadLine()) != null)
                    {
                        Console.WriteLine("Line: " + line);

                        if (string.IsNullOrWhiteSpace(line))
                            continue;

                        string[] parts = line.Split(';');

                        if (parts.Length != 4)
                            continue;

                        if (double.TryParse(parts[2], NumberStyles.Any, CultureInfo.CurrentCulture, out double avg)
                            && double.TryParse(parts[1], out double age))
                        {
                            Student student = new Student
                            {
                                Name = parts[0],
                                NeptunCode = parts[3],
                                Average = avg,
                                Age = age
                            };

                            students.Add(student);
                        }
                    }

                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error while loading" + ex.Message);
            }
        }
    }
}
