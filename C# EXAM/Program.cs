using C__EXAM;
namespace C__EXAM

{
    internal class Program
    {
        static void Main(string[] args)
        {
            Subject English = new Subject(1, "English");

            FinalExam finalExam = new FinalExam(90, 2);

            Answer[] q1Ans =
            {
                new Answer (1, "true"),
                new Answer (2, "false")
            };

            TrueFalseQ q1 = new TrueFalseQ("Q1", "The word Cat is a noun ", 5, q1Ans, q1Ans[0]);

            Answer[] q2ans =
            {
                new Answer (1, "go"), new Answer (2, "went"),
                new Answer (3, "gone")

            };

            MCQQuestion q2 = new MCQQuestion("Q2", "past tense of Go is : ", 5, q2ans, q2ans[1]);

            finalExam.Questions.Add(q1);
            finalExam.Questions.Add(q2);

            English.CreateExam(finalExam);

            English.SubExam.ShowExam();

            Exam copy = (Exam)finalExam.Clone();
            Console.WriteLine($"copy exam: {copy}");

            PracticalExam practical = new PracticalExam(60, 3);

            if (finalExam.CompareTo(practical) > 0)
                Console.WriteLine("final exam has more questions");
            else
                Console.WriteLine("practical exam has more questions");
        }


    }
}
