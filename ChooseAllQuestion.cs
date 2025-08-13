using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static ConsoleAppITI07.Program;

namespace ConsoleAppITI07
{
	internal class ChooseAllQuestion : Question
	{
		public ChooseAllQuestion(string header, string body, int marks, Answer[] answers)
			: base(header, body, marks, answers) { }

		public override void Show()
		{
			Console.WriteLine($"{Header}\n{Body}");
			for (int i = 0; i < Answers.Length; i++)
				Console.WriteLine($"{i + 1}. {Answers[i].Text}");
			Console.WriteLine(" Enter numbers separated by spaces . (Ex :1 3)");
		}

		public override int GetAnswer()
		{
			string[] inputs = Console.ReadLine().Split(' ');
			int score = 0;
			for (int i = 0; i < Answers.Length; i++)
			{
				bool selected = Array.Exists(inputs, x => int.Parse(x) - 1 == i);
				if (Answers[i].IsCorrect == selected)
					score += Marks / 2;
			}
			return score;
		}
	}
}
