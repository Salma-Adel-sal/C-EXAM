using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C__EXAM
{
    internal abstract class Question
    {
        public string Header { get; set; }
        public string Body { get; set; }
        public double Mark {  get; set; }
        public Answer[] AnswerList { get; set; }
        public Answer RightAnswer { get; set; }

        protected Question(string header , string body , double mark , Answer[] answerlist , Answer rightanswer)
        {
            Header = header;
            Body = body;
            Mark = mark;
            AnswerList = answerlist;
            RightAnswer = rightanswer;
        }

        public abstract void DisplayQuestion();
    }
}
