using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project_OOP
{
    public class MultipleChoiceQuestion : Question
    {

        public List<string> Options { get; private set; }
        public string CorrectAnswer { get; private set; }

        public MultipleChoiceQuestion(string text, int marks, List<string> options, string correctAnswer) : base(text, marks)
        {
            Options = options;
            CorrectAnswer = correctAnswer;
        }

        public override bool CheckAnswer(string studentAnswer)
        {
            return studentAnswer.Trim().Equals(CorrectAnswer);
        }
        public override void Display()
        {
            Console.WriteLine($"[MCQ] {Text} ({Marks} Marks)");
        }
    }
}
