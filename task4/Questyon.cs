using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

 namespace task4
{
    namespace ExamSystem
    {
        class Question
        {
            public string Text { get; set; }
            public bool Answer { get; set; }
            public string Level { get; set; } // Easy / Hard
            public int Mark { get; set; }

            public Question(string text, bool answer, string level, int mark)
            {
                Text = text;
                Answer = answer;
                Level = level;
                Mark = mark;
            }
        }
    }
}
