using System;
using System.Collections.Generic;
using System.Linq;
namespace ConsoleAppITI07
{
	internal class PracticalExam : Exam
	{
		public PracticalExam(Question[] questions, Subject subject)
			: base(questions, subject) { }

		public override void ShowExam()
		{
			Console.WriteLine($"Practical Exam for {Subject.Name}");
			int total = 0;
			foreach (var question in Questions)
			{
				question.Show();
				total += question.GetAnswer();
			}

			Console.WriteLine($"\nFinal Grade: {total}/{60}");

		}
	}
}
