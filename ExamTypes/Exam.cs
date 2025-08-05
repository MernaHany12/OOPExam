using OOPExam.Questions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPExam.ExamType
{
   public abstract class Exam
    {
        public int Time { get; set; }
        public int NumberOfQuestions { get; set; }
        public Question[] Questions { get; set; }

        protected Exam(int time, int numberOfQuestions)
        {
            Time = time;
            NumberOfQuestions = numberOfQuestions;
            Questions = new Question[numberOfQuestions];
        }

        protected Exam(int time)
        {
            Time = time;
        }

        public abstract void CreateExam();
        public abstract void ShowExam();

        public void TakeExam()
        {
            Console.Clear();
            Console.WriteLine("=====================================");
            Console.WriteLine("           Starting Exam");
            Console.WriteLine("=====================================\n");

            foreach (var question in Questions)
            {
                question.DisplayQuestion();
                int userAnswerId;
                do
                {
                    Console.Write("Enter your answer ID: ");
                } while (!int.TryParse(Console.ReadLine(), out userAnswerId) || !question.Answers.Any(a => a.answerId == userAnswerId));

                question.UserAnswer = question.Answers.First(a => a.answerId == userAnswerId);
                Console.WriteLine("\n-------------------------------------\n");
            }
        }
    }
}
