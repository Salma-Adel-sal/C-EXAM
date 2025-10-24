using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C__EXAM
{
    internal class TrueFalseQ : Question
    {
        public TrueFalseQ( string header , string body , double mark , Answer[] answerlist , Answer rightanswer) : base (header, body, mark,answerlist, rightanswer)
        {
            
        }
        public override void DisplayQuestion()
        {
            Console.WriteLine($"{Header} ({Body}) ({Mark} marks)");
            Console.WriteLine("1.true");
            Console.WriteLine("2.false");
        }
    }
}
