using System;
using System.Collections.Generic;
using System.Text;

namespace V3Patterni.Flyweight
{
	public class CharacterFactory
	{
		private Dictionary<char, ICharacter> characters = new Dictionary<char, ICharacter>();

		public ICharacter GetCharacter(char symbol)
		{
			if(!characters.ContainsKey(symbol))
            {
				characters.Add(symbol, new Character(symbol, 10, 7, 6, 2));
            }
			return characters[symbol];
		}
	}
}
