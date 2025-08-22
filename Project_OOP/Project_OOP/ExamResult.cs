using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project_OOP
{
   public class ExamResult
    {
        public Student Student { get; set; }
        public Exam Exam { get; set; }
        public int Score { get; set; }
        public bool IsPass { get; set; }

        public ExamResult(Student student, Exam exam, int score, bool isPass)
        {
            Student = student;
            Exam = exam;
            Score = score;
            IsPass = isPass;
        }

       
        public void DisplayReport()
        {
            Console.WriteLine("------ Exam Report ------");
            Console.WriteLine($"Exam Title : {Exam.Title}");
            Console.WriteLine($"Student    : {Student.Name}");
            Console.WriteLine($"Course     : {Exam.Course.Title}");
            Console.WriteLine($"Score      : {Score}/{Exam.TotalMarks()}");
            Console.WriteLine($"Status     : {(IsPass ? " Pass" : " Fail")}");
            Console.WriteLine("-------------------------\n");
        }
    }
}
