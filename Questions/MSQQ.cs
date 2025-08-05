using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPExam.Questions
{
    internal class MSQQ(string body, int mark) : Question("MCQ Question", body, mark)
    {
        public override void DisplayQuestion()
        {
            Console.WriteLine($"{Header}\t\tMark: ({Mark})");
            Console.WriteLine(Body);
            foreach (var answer in Answers)
            {
                Console.WriteLine(answer);
            }
        }
    }

}

