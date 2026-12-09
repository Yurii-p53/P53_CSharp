using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace P53_CSharp
{
    class Student
    {
       
        DateOnly dateOfBirth;

        string name = "Vasya Pupkin";

        public const string country = "Ukraine";

        public readonly string group;

        static Student()
        {
            Console.WriteLine("Static constructor");
        }

        public Student()
        {

            dateOfBirth = new DateOnly(2000, 1, 1);
        }

        public Student(string name, DateOnly dateOfBirth)
        {
            this.name = name;
            this.dateOfBirth = dateOfBirth;
            group = "P53";

        }

        
    }
}