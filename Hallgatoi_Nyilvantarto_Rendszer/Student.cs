using System;
using System.Collections.Generic;
using System.Text;

namespace Hallgatoi_Nyilvantarto_Rendszer
{
    public class Student
    {
        public string name;
        public string neptunCode;
        public double average;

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
            return $"{Name};{NeptunCode};{Average}";
        }
    }
}
