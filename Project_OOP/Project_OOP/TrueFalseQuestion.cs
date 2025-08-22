using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project_OOP
{
    public class TrueFalseQuestion : Question
    {
        public bool CorrectAnswer { get; private set; }
        public TrueFalseQuestion(string text, int marks, bool correctAnswer) : base(text, marks)
        {
            CorrectAnswer = correctAnswer;
        }

        public override bool CheckAnswer(string studentAnswer)
        {
            studentAnswer = studentAnswer.ToLower();
            if (studentAnswer == "true" || studentAnswer == "صح") return CorrectAnswer == true;
            if (studentAnswer == "false" || studentAnswer == "خطأ") return CorrectAnswer == false;

            return false;
        }
        public override void Display()
        {
            Console.WriteLine($"[True/False] {Text} ({Marks} Marks)");
            Console.WriteLine("1. True");
            Console.WriteLine("2. False");
        }
    }
}
