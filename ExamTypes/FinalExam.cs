using OOPExam.Qdata;
using OOPExam.Questions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPExam.ExamType
{
    internal class FinalExam : Exam
    {
        public FinalExam(int time, int numberOfQuestions) : base(time, numberOfQuestions)
        {
        }

        public override void CreateExam()
        {
            for (int i = 0; i < NumberOfQuestions; i++)
            {
                Console.Clear();
                Console.WriteLine($"--- Creating Question {i + 1} ---");
                Console.Write("Enter Question Type (1 for True/False, 2 for MCQ): ");
                int type = int.Parse(Console.ReadLine());

                Console.Write("Enter Question Header: ");
                string header = Console.ReadLine();
                Console.Write("Enter Question Body: ");
                string body = Console.ReadLine();
                Console.Write("Enter Question Mark: ");
                int mark = int.Parse(Console.ReadLine());

                if (type == 1)
                {
                    var question = new TrueFalseQuestion(header, body, mark);
                    Console.Write("Enter Right Answer ID (1 for True, 2 for False): ");
                    int rightAnswerId = int.Parse(Console.ReadLine());
                    question.RightAnswer = question.AnswerList.First(a => a.AnswerId == rightAnswerId);
                    Questions[i] = question;
                }
                else
                {
                    var question = new MCQQuestion(header, body, mark);
                    Console.Write("Enter number of choices: ");
                    int choiceCount = int.Parse(Console.ReadLine());
                    question.Answers = new Answer[choiceCount];
                    for (int j = 0; j < choiceCount; j++)
                    {
                        Console.Write($"Enter choice {j + 1}: ");
                        string choiceText = Console.ReadLine();
                        question.Answers[j] = new Answer(j + 1, choiceText);
                    }
                    Console.Write("Enter Right Answer ID: ");
                    int rightAnswerId = int.Parse(Console.ReadLine());
                    question.RightAnswer = question.Answers.First(a => a.answerId == rightAnswerId);
                    Questions[i] = question;
                }
            }
        }

        public override void ShowExam()
        {
            Console.Clear();
            Console.WriteLine("=====================================");
            Console.WriteLine("           Final Exam Results");
            Console.WriteLine("=====================================\n");
            int totalMarks = 0;
            int userGrade = 0;

            foreach (var question in Questions)
            {
                Console.WriteLine($"Q: {question.Body}");
                Console.WriteLine($"Your Answer: {question.UserAnswer.AnswerText}");
                Console.WriteLine($"Correct Answer: {question.RightAnswer.AnswerText}");
                if (question.UserAnswer.AnswerId != question.RightAnswer.answerId)
                {
                }
                else
                {
                    userGrade += (int)question.Mark;
                }
                totalMarks += (int)question.Mark;
                Console.WriteLine("-------------------------------------\n");
            }
            Console.WriteLine($"Your Grade: {userGrade} out of {totalMarks}");
        }
    }
}