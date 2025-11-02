using AnagementSystem.ExamSystem;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using task4.ExamSystem;

namespace task4
{
    public class Doctor
    {
        public string Name { get; set; }
        public Exam Exam { get; private set; }

        public Doctor(string name)
        {
            Name = name;
        }

        public void CreateExam()
        {
            Console.Write("Enter exam type (Final/Midterm): ");
            string type = Console.ReadLine()?.Trim();
            if (string.IsNullOrEmpty(type)) type = "Final";

            Exam = new Exam(type);

            Console.WriteLine("\nAdd 6 questions:");
            for (int i = 1; i <= 6; i++)
            {
                Console.WriteLine($"\nQuestion {i}:");

                Console.Write("Question text: ");
                string text = Console.ReadLine() ?? "";

                bool ans;
                while (true)
                {
                    Console.Write("Correct answer (true/false): ");
                    string s = Console.ReadLine();
                    if (bool.TryParse(s, out ans)) break;
                    Console.WriteLine("Please enter true or false.");
                }

                Console.Write("Level (Easy/Hard): ");
                string level = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(level)) level = "Easy";

                int mark;
                while (true)
                {
                    Console.Write("Mark: ");
                    string m = Console.ReadLine();
                    if (int.TryParse(m, out mark)) break;
                    Console.WriteLine("Enter a valid number.");
                }

                Exam.AddQuestion(new Question(text, ans, level, mark));
            }

            Console.WriteLine("\nQuestions added successfully.");
        }
    }
}




