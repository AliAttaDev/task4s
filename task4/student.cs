using AnagementSystem.ExamSystem;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using task4.ExamSystem;

namespace task4
{
    class Student
    {
        public string Name { get; set; }
        public Result Result { get; set; }

        public Student(string name)
        {
            Name = name;
        }

        public void TakeExam(Exam exam)
        {
            if (exam.QuestionBank.Count == 0)
            {
                Console.WriteLine("not found any qustion at fist doctor enter ?");
                return;
            }

            Console.Write("you need qustion  Easy or Hard؟ ");
            string level = Console.ReadLine();

            List<Question> selected = exam.GetQuestionsByLevel(level);

            if (selected.Count == 0)
            {
                Console.WriteLine("you don't qustion like that kind");
                return;
            }

            int total = 0;
            int score = 0;

            Console.WriteLine(" start answer:");
            foreach (var q in selected)
            {
                Console.WriteLine($"\n{q.Text}");
                Console.Write("your answer (true/false): ");
                bool studentAnswer = bool.Parse(Console.ReadLine());

                total += q.Mark;

                if (studentAnswer == q.Answer)
                    score += q.Mark;
            }

            Result = new Result(score, total);
            Console.WriteLine($"your result: {Result.Score} من {Result.TotalMarks}");
        }
    }

}
