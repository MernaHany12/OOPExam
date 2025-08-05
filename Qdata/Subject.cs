using OOPExam.ExamType;
using OOPExam.Qdata;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPExam.Qdata
{

    public class Subject
    {
        public int SubjectId { get; set; }
        public string SubjectName { get; set; }
        public Exam SubjectExam { get; set; }

        public Subject(int id, string name)
        {
            SubjectId = id;
            SubjectName = name;
        }

        public void CreateExam()
        {
            Console.Clear();
            Console.WriteLine($"--- Creating Exam for {SubjectName} ---");
            Console.Write("Enter Exam Type (1 for Practical, 2 for Final): ");
            int examType = int.Parse(Console.ReadLine());

            Console.Write("Enter Time for Exam (in minutes): ");
            int time = int.Parse(Console.ReadLine());

            Console.Write("Enter Number of Questions: ");
            int numQuestions = int.Parse(Console.ReadLine());

            if (examType == 1)
            {
                SubjectExam = new PracticalExam(time, numQuestions);
            }
            else
            {
                SubjectExam = new FinalExam(time, numQuestions);
            }
            SubjectExam.CreateExam();
        }
    }
}
    

