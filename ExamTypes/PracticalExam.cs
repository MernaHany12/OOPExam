using OOPExam.Questions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPExam.ExamType
{
    internal class PracticalExam :Exam
    {
        public PracticalExam(int time, int numQuestions) : base(time) { }

        public override void CreateExam()
        {
            throw new NotImplementedException();
        }

        public override void ShowExam()
        {
            Console.WriteLine("--- Practical Exam ---");
            foreach (var question in Questions)
            {
                Console.WriteLine(question); 

                foreach (var answer in question.Answers)
                {
                    Console.WriteLine(answer);
                }

                Console.Write("Enter your answer ID: ");
                int.Parse(Console.ReadLine()); 
            }
            Console.WriteLine("--- Exam Finished ---");
            Console.WriteLine("--- Showing Correct Answers ---");
            foreach (var question in Questions)
            {
                Console.WriteLine($"Question: {question.Body}");
                Console.WriteLine($"Correct Answer is: {question.RightAnswer}");
            }
        }
    }
}
