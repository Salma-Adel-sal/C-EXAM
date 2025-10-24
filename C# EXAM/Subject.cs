using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C__EXAM
{
    internal class Subject
    {
        public int SubjectId { get; set; }
        public string SubjectName { get; set; }
      
        public Exam SubExam { get; set; }

        public Subject(int id , string name)
        {
          SubjectId = id;
            SubjectName = name;
            
        }
        public void CreateExam (Exam exam)
        {
            SubExam = exam;
            Console.WriteLine($"{SubjectName} exam has been created");
        }

        public override string ToString()
        {
            return $"subject id : {SubjectId} , subject name = {SubjectName}";
        }
    }
}
