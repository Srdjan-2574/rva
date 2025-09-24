using System;
using System.Collections.Generic;
using System.Text;

namespace V3Patterni.AbstractFactory
{
	public class EUSneakers : ISneakers
	{
		private int size;

		public EUSneakers(int size)
		{
			this.size = size;
		}

		public void DisplayInfo()
		{
			Console.WriteLine($"EU sneakers, size: {size} [Made in EU]");
		}
	}
}
