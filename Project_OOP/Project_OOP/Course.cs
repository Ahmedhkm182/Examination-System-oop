using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project_OOP
{
   public class Course
    {
        private static int next_Id = 1;
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public int MaximumDegree { get; set; }

        public Course(string title , string description , int maxdegree)
        {
            Id = next_Id++;
            Title = title;
            Description = description;
            MaximumDegree = maxdegree;
        }
    }
}
