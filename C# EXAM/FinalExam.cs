using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C__EXAM
{
    internal class FinalExam : Exam
    {
        public FinalExam(int time , int numberofquestion) : base(time , numberofquestion) 
        {
            
        }

        public override void ShowExam()
        {
            Console.WriteLine("final Exam");
            double total = 0;

            foreach(Question questions in Questions)
            {
                questions.DisplayQuestion();
                Console.WriteLine($"correct answer : {questions.RightAnswer.AnswerText}");
                Console.WriteLine();
                total += questions.Mark;
            }
            Console.WriteLine($"TOTAL MARKS : {total}");
        }
    }
}
