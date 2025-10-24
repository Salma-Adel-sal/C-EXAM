using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C__EXAM
{
    internal class MCQQuestion : Question
    {
        public MCQQuestion(string header , string body , double mark , Answer[] answerlist , Answer rightanswer) : base(header, body, mark, answerlist, rightanswer)
        {
            
        }
        public override void DisplayQuestion()
        {
            Console.WriteLine($"{Header} ({Body}) ({Mark} marks)");
            foreach (Answer answer in AnswerList)
                Console.WriteLine(answer.AnswerText);
        }
    }
}
