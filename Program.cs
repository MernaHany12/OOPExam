using OOPExam.ExamType;
using OOPExam.Qdata;
using OOPExam.Questions;

namespace OOPExam
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
                Subject oopSubject = new Subject(101, "Object-Oriented Programming");
                oopSubject.CreateExam();

                Console.Clear();
                Console.WriteLine("Press any key to start the exam...");
                Console.ReadKey();

                oopSubject.SubjectExam.TakeExam();

                Console.Clear();
                Console.WriteLine("Exam finished! Press any key to see the results.");
                Console.ReadKey();

                oopSubject.SubjectExam.ShowExam();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred: {ex.Message}");
            }
            finally
            {
                Console.WriteLine("\nThank you for using the Examination System!");
            }
        }
    }
    }


        
    

    
