using System;
using System.IO;

namespace Main
{
	class Test
	{
		static void Main()
		{
			string correctfile = "userfile.json";
			if (!File.Exists(correctfile)) File.Create(correctfile);
			while (true)
			{
				Console.Clear();
				Console.WriteLine("0:exit\n1:edit file\n2:read file");
				System.ConsoleKeyInfo userInput = Console.ReadKey(true);
				if (userInput.Key == ConsoleKey.D0 ) return;
				else if (userInput.Key == ConsoleKey.D1)
				{
					Console.WriteLine("enter editing mode");
					string userText = Console.ReadLine();
					File.WriteAllText(correctfile, userText);
					Console.Clear();
					Console.WriteLine("file saved");
					Task.Delay(500).Wait();
					continue;
				}
				else if (userInput.Key == ConsoleKey.D2)
				{
					string humanizer = File.ReadAllText(correctfile);
					Console.WriteLine(humanizer);
					Console.ReadKey();
				}
				else continue;
			} 
		}

	}
}