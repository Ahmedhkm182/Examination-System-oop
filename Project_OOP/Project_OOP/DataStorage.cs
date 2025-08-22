using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project_OOP
{
   public class DataStorage
    {
        public List<Course> Courses { get; private set; } = new List<Course>();
        public List<Student> Students { get; private set; } = new List<Student>();
        public List<Instructor> Instructors { get; private set; } = new List<Instructor>();
        public List<Exam> Exams { get; private set; } = new List<Exam>();

        
        public void AddCourse(Course course)
        {
            Courses.Add(course);
            Console.WriteLine($" Course '{course.Title}' added.");
        }

        
        public void AddStudent(Student student)
        {
            Students.Add(student);
            Console.WriteLine($" Student '{student.Name}' added.");
        }

        
        public void AddInstructor(Instructor instructor)
        {
            Instructors.Add(instructor);
            Console.WriteLine($" Instructor '{instructor.Name}' added.");
        }

       
        public void AddExam(Exam exam)
        {
            Exams.Add(exam);
            Console.WriteLine($" Exam '{exam.Title}' added.");
        }

        
        public void DisplaySummary()
        {
            Console.WriteLine("\n====== System Data Summary ======");
            Console.WriteLine($"Courses    : {Courses.Count}");
            Console.WriteLine($"Students   : {Students.Count}");
            Console.WriteLine($"Instructors: {Instructors.Count}");
            Console.WriteLine($"Exams      : {Exams.Count}");
            Console.WriteLine("=================================\n");
        }
    }
}
