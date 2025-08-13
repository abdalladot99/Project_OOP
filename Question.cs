using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static ConsoleAppITI07.Program;

namespace ConsoleAppITI07
{
	internal abstract class Question
	{
		public string Header;
		public string Body;
		public int Marks;
		public Answer[] Answers;

		public Question(string header, string body, int marks, Answer[] answers)
		{
			Header = header;
			Body = body;
			Marks = marks;
			Answers = answers;
		}

		public abstract void Show();
		public abstract int GetAnswer();
	}
}
