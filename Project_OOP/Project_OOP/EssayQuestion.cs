using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project_OOP
{
    public class EssayQuestion : Question
    {

        public EssayQuestion(string text, int marks) : base(text, marks)
        {
        }

        public override bool CheckAnswer(string studentAnswer)
        {
            return false;
        }
        public override void Display()
        {
            Console.WriteLine($"[Essay] {Text} ({Marks} Marks)");
            Console.WriteLine("Answer: ____________________________");
        }
    }
}
