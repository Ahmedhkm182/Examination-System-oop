using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project_OOP
{
   public class Instructor
    {
        private static int _nextId = 1;
        public int Id { get; set; }
        public string Name { get; set; }
        public string Specialization { get; set; }
        public  List<Course>  courses { get; set; }
        public Instructor(string name , string specialization)
        {
            Id = _nextId++;
            Name = name;
            Specialization = specialization;

        }

    }
}
