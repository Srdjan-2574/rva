using System;
using System.Collections.Generic;
using System.Text;

namespace V4Patterni.MVC
{
	public class CalculatorController
	{
		private readonly CalculatorModel model;

		public CalculatorController(CalculatorModel model)
		{
			this.model = model;
		}

		public void HandleInput(string input)
		{
			string[] parts = input.Split(' ');
			if(parts.Length == 0)
            {
				return;
            }

			string command = parts[0].ToLower();

			switch(command)
            {
				case "add":
					if(int.TryParse(parts[1], out int x))
                    {
						model.ExecuteCommand(new AddCommand(model, x));
                    }
					break;
				case "sub":
					if (int.TryParse(parts[1], out int y))
					{
						model.ExecuteCommand(new SubtractCommand(model, y));
					}
					break;
				case "undo":
					model.Undo();
					break;
				case "redo":
					model.Redo();
					break;
				default:
					Console.WriteLine("Invalid command. Use add/sub/undo/redo");
					break;
			}
		}
	}
}
