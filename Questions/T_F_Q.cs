using OOPExam.Qdata;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPExam.Questions
{
   public class TFQ : Question
    {
        public TrueFalseQuestion(string header, string body, int mark) : base(header, body, mark)
        {
            Answers = new Answer[2];
            Answers[0] = new Answer(1, "True");
            Answers[1] = new Answer(2, "False");
        }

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
