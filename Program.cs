using System;
namespace ConsoleAppITI07
{
    internal class Program
    {
		public enum QuestionType
		{
			TrueFalse,
			ChooseOne,
			ChooseAll
		}

 		public class Answer
		{
			public string Text;
			public bool IsCorrect;
		}

	  
		static void Main(string[] args)
        {
			bool again=true;
			while (again)
			{
				Subject subject = new Subject("C# Programming");

				Question[] questions = new Question[3];

				questions[0] = new TrueFalseQuestion("Q1", "C# is a strongly typed language.", 10,
					new Answer[] {
				new Answer { Text = "True", IsCorrect = true },
				new Answer { Text = "False", IsCorrect = false },
					});

				questions[1] = new ChooseOneQuestion("Q2", "Which of these is a value type?", 20,
					new Answer[] {
					new Answer { Text = "class", IsCorrect = false },
					new Answer { Text = "int", IsCorrect = true },
					new Answer { Text = "string", IsCorrect = false },
					});

				questions[2] = new ChooseAllQuestion("Q3", "Select reference types:", 30,
					new Answer[] {
					new Answer { Text = "int", IsCorrect = false },
					new Answer { Text = "string", IsCorrect = true },
					new Answer { Text = "object", IsCorrect = true },
					});

				Exam exam = new PracticalExam(questions, subject);
				exam.ShowExam();
				 

				Console.WriteLine("Once again (Enter Number) ? 1.Yes      2.NO");

				var input =int.Parse(Console.ReadLine());
				if (input == 1)
					again = true;
				else
					break;


 			}
			 

		}
    }
}
