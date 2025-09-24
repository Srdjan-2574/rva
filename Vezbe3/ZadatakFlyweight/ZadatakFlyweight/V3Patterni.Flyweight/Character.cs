using System;
using System.Collections.Generic;
using System.Text;

namespace V3Patterni.Flyweight
{
	public class Character : ICharacter
	{
		private char symbol;
		private int height;
		private int width;
		private int ascent;
		private int descent;

		public Character(char symbol, int height, int width, int ascent, int descent)
        {
			this.symbol = symbol;
			this.height = height;
			this.width = width;
			this.ascent = ascent;
			this.descent = descent;
        }

        public void Display(int pointSize)
        {
			Console.WriteLine($"Rendering character: '{symbol}', Point size: {pointSize}pt [H: {height}, W:{width}, A:{ascent}, D:{descent}]");
        }
    }
}
