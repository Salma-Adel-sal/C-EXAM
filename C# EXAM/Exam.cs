using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C__EXAM
{
    internal abstract class Exam : ICloneable , IComparable<Exam>
    {
        public int Time {  get; set; }
        public int NumberOfQuestion { get; set; }
        public List<Question> Questions { get; set; }

        public Exam(int time, int numberofquestion)
        {
            Time = time;
            NumberOfQuestion = numberofquestion;
            Questions = new List<Question>();
        }
        public abstract void ShowExam();

        public object Clone()
        {
            return MemberwiseClone();
        }

        public int CompareTo(Exam? other)
        {
            if (other == null)
                return 1;
            return NumberOfQuestion.CompareTo(other.NumberOfQuestion);
        }
        public override string ToString()
        {
            return $"Exam Time : {Time} min , Number Of Question : {NumberOfQuestion}";
        }
    }
}
