using OOPExam.Qdata;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPExam.Questions
{
   public abstract class Question
    {
        internal object UserAnswer;

        public string Header { get; set; }
        public string Body { get; set; }
        public double Mark { get; set; }
        public Answer[] Answers { get; set; }
        public Answer RightAnswer { get; set; }

        protected Question(string QHeader, string QBody, int QMark)
        {
            Header = QHeader;
            Body = QBody;
            Mark = QMark;
        }
        public int CompareTo(Question? other)
        {
            if (other == null) return 1;
            return this.Mark.CompareTo(other.Mark);
        }
        public override string ToString()
        {
            return $"{Header}\n{Body}\nMark: {Mark}";
        }

        public override object Clone
        {
            get
            {
                var clone = new TrueFalseQuestion(Header, Body, Mark);
                clone.RightAnswer = (Answer)RightAnswer.Clone();
                return clone;
            }
        }

        public abstract void DisplayQuestion();

        public object Clone()
        {
            return this.MemberwiseClone();
        }
    }
}
