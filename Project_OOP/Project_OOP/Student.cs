using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project_OOP
{
   public class Student
    {
        private static int _nextId = 100;
        public int Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public List<Course> courses { get; set; } = new List<Course>();

        public Student(string name , string email)
        {
            Id = _nextId++;
            Name = name;
            Email = email;
        }
    }
}
