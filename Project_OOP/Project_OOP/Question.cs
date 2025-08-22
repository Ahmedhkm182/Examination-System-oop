using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project_OOP
{
  public abstract class Question
    {
        private static int _nextQuestion = 1;
        public int QuestionId { get; set; }
        public string Text { get; set; }
        public int Marks { get; set; }

        public Question(string text , int marks)
        {
            QuestionId = _nextQuestion++;
            Text = text;
            Marks = marks;
        }

        public abstract bool CheckAnswer(string studentAnswer);
        public abstract void Display();

    }
}
