using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPExam.Qdata
{
    public class Answer
    {
        public int answerId {  get; set; }
        public string answertext { get; set; }
        public object AnswerText { get; internal set; }

        public Answer(int answerID, string answerText)
        {
            answerId = answerID;
            answertext = answerText;
        }
        public override string ToString()
        {
            return $"{answerId}. {answertext}";
        }

       
    }
    
}
