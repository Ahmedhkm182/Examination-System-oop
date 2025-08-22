using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project_OOP
{
   public class Exam
    {
        private static int _nextId = 1;
        public int Id { get; private set; }
        public string Title { get; set; }
        public Course Course { get; private set; }
        public List<Question> Questions { get; private set; } = new List<Question>();
        public bool IsStarted { get; private set; } = false;
        public List<ExamResult> Results { get; private set; } = new List<ExamResult>();

        public Exam(string title, Course course)
        {
            Id = _nextId++;
            Title = title;
            Course = course;
        }

        public int TotalMarks()
        {
            int sum = 0;
            for (int i = 0; i < Questions.Count; i++)
                sum += Questions[i].Marks;
            return sum;
        }

        public bool AddQuestion(Question question)
        {
            if (IsStarted)
            {
                Console.WriteLine("Exam can’t be modified after it has started.");
                return false;
            }

            int newMarks = 0;

            switch (question)
            {
                case MultipleChoiceQuestion mcq:
                    newMarks = mcq.Marks;
                    break;

                case TrueFalseQuestion tfq:
                    newMarks = tfq.Marks;
                    break;

                case EssayQuestion eq:
                    newMarks = eq.Marks;
                    break;

                default:
                    newMarks = 0; 
                    break;
            }
            if (TotalMarks() + newMarks > Course.MaximumDegree)
            {
                Console.WriteLine("Cannot add question: total marks will exceed course maximum.");
                return false;
            }

            Questions.Add(question);
            Console.WriteLine("Question added successfully.");
            return true;
        }

        public bool EditQuestion(int index, Question newQuestion)
        {
            if (IsStarted)
            {
                Console.WriteLine("It is not possible to modify after the exam has started.");
                return false;
            }
            if (index < 0 || index >= Questions.Count)
            {
                Console.WriteLine("The question does not exist.");
                return false;
            }

           
            Questions.RemoveAt(index);
            return AddQuestion(newQuestion);
        }
        
        public bool RemoveQuestion(int index)
        {
            if (IsStarted)
            {
                Console.WriteLine("It is not possible to modify after the exam has started.");
                return false;
            }
            if (index < 0 || index >= Questions.Count)
            {
                Console.WriteLine("The question does not exist.");
                return false;
            }

            Questions.RemoveAt(index);
            Console.WriteLine("The question has been deleted.");
            return true;
        }

        public void StartExam()
        {
            IsStarted = true;
            Console.WriteLine(" Exam has started, no modifications allowed.");
        }
        
        public Exam DuplicateForAnotherCourse(Course newCourse)
        {
            Exam newExam = new Exam(this.Title + " (Copy)", newCourse);
            foreach (var q in Questions)
            {
                newExam.AddQuestion(q); 
            }
            return newExam;
        }

        public void CompareStudents(Student s1, Student s2)
        {
            var r1 = Results.Find(r => r.Student == s1);
            var r2 = Results.Find(r => r.Student == s2);

            if (r1 == null || r2 == null)
            {
                Console.WriteLine(" One or both students have not taken this exam.");
                return;
            }

            Console.WriteLine($"\n Comparing {s1.Name} and {s2.Name} in {Title}:");
            Console.WriteLine($"{s1.Name}: {r1.Score}/{TotalMarks()}");
            Console.WriteLine($"{s2.Name}: {r2.Score}/{TotalMarks()}");

            if (r1.Score > r2.Score)
                Console.WriteLine($" {s1.Name} scored higher!");
            else if (r2.Score > r1.Score)
                Console.WriteLine($" {s2.Name} scored higher!");
            else
                Console.WriteLine(" Both students scored the same!");
        }

    }
}
