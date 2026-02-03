using System;
using System.Collections.Generic;
using System.Text;

namespace student_management_system
{
    public class Student
    {
        public string name;
        public string neptunCode;
        public double average;
        public double age;

        public double Age
        {
            get { return age; }
            set 
            {
                if (value > 120 || value < 18)
                    throw new ArgumentException("Age cant be under 18 or over 120");
                age = value;
            }
        }
        public string Name
        {
            get {  return name; }
            set
            {
                if(string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Name cannot be empty");

                name = value;
            }
        }

        public string NeptunCode
        {
            get { return neptunCode; }
            set
            {
                if (value.Length != 6)
                    throw new ArgumentException("Neptun code must be 6 characters");

                neptunCode = value;
            }
        }

        public double Average
        {
            get { return  average; }
            set
            {
                if (0 > value || 5 < value)
                    throw new ArgumentException("Average must be between 0 and 5");

                average = value;
            }
        }

        public override string ToString()
        {
            return $"{Name};{Age};{Average};{NeptunCode}";
        }
    }
}
