using OOPExam.Questions;

namespace OOPExam
{
    internal class MCQQuestion : Question
    {
        private string v1;
        private int v2;

        public MCQQuestion(string v1, int v2)
        {
            this.v1 = v1;
            this.v2 = v2;
        }
    }
}