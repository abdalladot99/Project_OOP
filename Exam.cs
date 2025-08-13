using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppITI07
{
	internal abstract class Exam
	{
		public Question[] Questions;
		public Subject Subject;

		public Exam(Question[] questions, Subject subject)
		{
			Questions = questions;
			Subject = subject;
		}

		public abstract void ShowExam();
	}
}
