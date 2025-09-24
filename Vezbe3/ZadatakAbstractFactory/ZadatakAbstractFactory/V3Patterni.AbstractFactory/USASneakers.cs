using System;
using System.Collections.Generic;
using System.Text;

namespace V3Patterni.AbstractFactory
{
	public class USASneakers : ISneakers
	{
		private int size;

		public USASneakers(int size)
		{
			this.size = size;
		}

		public void DisplayInfo()
		{
			Console.WriteLine($"USA sneakers, size: {size} [Made in USA]");
		}
	}
}
