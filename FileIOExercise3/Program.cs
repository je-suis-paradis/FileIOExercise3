#nullable disable

using System;
using System.IO;
using Newtonsoft.Json;

namespace FileIOExercise

{
	class Program
	{
		public class SimpleQuiz
		{
			public string Title { get; set; }
			public string Topic { get; set; }
			public int NumberOfQuestions { get; set; }
		}

		static void Main()
		{
			// a. Get AppData for local directory
			string addDataPath = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);

			// b. Create folder for the app
			string appFolder = Path.Combine(addDataPath, "QuizApp");
			Directory.CreateDirectory(appFolder);

			// Creates filePath should it not exist
			Console.WriteLine($"App folder: {appFolder}");

			// c. Create file path
			string filePath = Path.Combine(appFolder, "quiz1.json");

			// d. Create and save a quiz
			SimpleQuiz quiz = new SimpleQuiz
			{
				Title = "Biology Basics",
				Topic = "Cells",
				NumberOfQuestions = 10
			};
			string jsonString = JsonConvert.SerializeObject(quiz, Formatting.Indented);
			File.WriteAllText(filePath, jsonString);

			Console.WriteLine($"Quiz saved to: {filePath}");

			// e. Read it back
			string jsonContent = File.ReadAllText(filePath);
			SimpleQuiz loadedQuiz = JsonConvert.DeserializeObject<SimpleQuiz>(jsonContent);

			Console.WriteLine($"Loaded: {loadedQuiz.Title}");

			// f. List all files in the folder
			Console.WriteLine($"\nFiles in the QuizApp folder: ");

			foreach (string file in Directory.GetFiles(appFolder))
			{
				Console.WriteLine($" - {Path.GetFileName(file)}");

			}
		}
	}
}
