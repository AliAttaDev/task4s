using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace task4
{
    namespace ExamSystem
    {
        class Result
        {
            public int Score { get; set; }
            public int TotalMarks { get; set; }

            public Result(int score, int totalMarks)
            {
                Score = score;
                TotalMarks = totalMarks;
            }
        }
    }
}
