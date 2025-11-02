using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using task4;
using task4.ExamSystem;


namespace ExamSystem
{
    public class Exam
    {
        public string ExamType { get; set; }
        public List<Question> QuestionBank { get; set; }

        public Exam(string examType)
        {
            ExamType = examType;
            QuestionBank = new List<Question>();
        }

        public void AddQuestion(Question q)
        {
            QuestionBank.Add(q);
        }

        public List<Question> GetQuestionsByLevel(string level, int count = 6)
        {
            return QuestionBank
                .Where(q => q.Level.Equals(level, StringComparison.OrdinalIgnoreCase))
                .Take(count)
                .ToList();
        }
    }
