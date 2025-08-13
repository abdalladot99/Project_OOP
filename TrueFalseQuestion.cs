using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static ConsoleAppITI07.Program;

namespace ConsoleAppITI07
{
	internal class TrueFalseQuestion : Question
	{
		public TrueFalseQuestion(string header, string body, int marks, Answer[] answers)
			: base(header, body, marks, answers) { }

		public override void Show()
		{
			Console.WriteLine($"{Header}\n{Body}");
			Console.WriteLine("1. True\n2. False");
		}

		public override int GetAnswer()
		{
			int input = int.Parse(Console.ReadLine());
			return Answers[input - 1].IsCorrect ? Marks : 0;
		}
	}

}
